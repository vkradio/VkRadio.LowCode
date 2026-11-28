using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.SystemFunctionalTypes;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

public abstract class DBSchemaDomainModel
{
    protected readonly Dictionary<Guid, TableAndSourceCorrespondence> _tableAndSourceCorrespondences = [];
    protected bool _supportsForeignKeyConstraints;

    protected abstract Table CreateTable(EntityDefinition entityDefinition);

    protected virtual string GenerateTableName(EntityDefinition entityDefinition) => NameHelper.NameToUnderscoreSeparatedName(entityDefinition.Names[NaturalLanguageEnum.En]);

    protected abstract ValueField CreateTableFieldValue(TableAndEntityCorrespondence correspondense, PropertyDefinition propertyDefinition);

    protected abstract ForeignKeyField CreateForeignKeyField(TableAndEntityCorrespondence correspondense, PropertyDefinition propertyDefinition);

    protected abstract PredefinedInsert CreatePredefinedInsert(Table table, SchemaDeploymentScript schemaDeploymentScript);

    protected abstract FieldValueKey CreateFieldValueKey(PredefinedInsert predefinedInsert, ITableField field, Guid value);

    protected abstract string GetValueStringForRefId(SRefObject value);

    protected abstract string GetValueStringForUniqueCode(Guid value);

    /// <summary>
    /// Get a string representation of a call to unique code (GUID) generation function
    /// </summary>
    /// <returns></returns>
    protected abstract string GetDefaultStringRepForUniqueCodeGenerator();

    protected abstract SchemaDeploymentScript CreateSchemaDeploymentScript();

    public DomainModel DomainModel { get; protected set; }

    public ArtefactGeneratorSql ArtefactGeneratorSql { get; protected set; }

    public SchemaDeploymentScript SchemaDeploymentScript { get; protected set; } = default!;

    public IReadOnlyDictionary<Guid, TableAndSourceCorrespondence> TableAndSourceCorrespondences => _tableAndSourceCorrespondences.AsReadOnly();

    public bool GenerateConstraintsInline { get; protected set; }

    public static string GetReferencedTableName(PropertyCorrespondence propertyCorrespondence, IDictionary<Guid, TableAndSourceCorrespondence> tableAndSourceCorrespondence)
    {
        string refTableName;

        if (propertyCorrespondence.PropertyDefinition.FunctionalType is PFTReferenceValue pftRefVal)
        {
            refTableName = ((TableAndEntityCorrespondence)tableAndSourceCorrespondence[pftRefVal.RelationshipReference.ReferenceDefinition.Id]).Table.Name;
        }
        else
        {
            var pftTableOwner = propertyCorrespondence.PropertyDefinition.FunctionalType as PFTTableOwner;

            if (pftTableOwner is not null)
            {
                refTableName = ((TableAndEntityCorrespondence)tableAndSourceCorrespondence[pftTableOwner.RelationshipTable.PropertyDefinitionInOwner.OwnerDefinition.Id]).Table.Name;
            }
            else
            {
                var pftConnector = propertyCorrespondence.PropertyDefinition.FunctionalType as PFTConnector;

                if (pftConnector is not null)
                {
                    var otherEnd = pftConnector.RelationshipConnector.End1.PropertyDefinition.Id == propertyCorrespondence.PropertyDefinition.Id
                        ? pftConnector.RelationshipConnector.End2.PropertyDefinition
                        : pftConnector.RelationshipConnector.End1.PropertyDefinition;

                    refTableName = ((TableAndEntityCorrespondence)tableAndSourceCorrespondence[otherEnd.OwnerDefinition.Id]).Table.Name;
                }
                else
                {
                    throw new ApplicationException(string.Format("Unknown reference type for property Id {0}: {1}.", propertyCorrespondence.PropertyDefinition.Id, propertyCorrespondence.PropertyDefinition.FunctionalType.GetType().Name));
                }
            }
        }

        return refTableName;
    }

    public void InitGeneration()
    {
        SchemaDeploymentScript = CreateSchemaDeploymentScript();

        #region 1. Generate table declarations based on data object type definitions
        foreach (var entityDef in DomainModel.AllEntityDefinitions.Values)
        {
            var tableDef = CreateTable(entityDef);

            var correspondence = new TableAndEntityCorrespondence(tableDef, this, entityDef);

            _tableAndSourceCorrespondences.Add(correspondence.EntityDefinition.Id, correspondence);

            SchemaDeploymentScript.Tables.Add(tableDef.Name, tableDef);

            foreach (var propDef in entityDef.PropertyDefinitions.Values)
            {
                ITableField? field = null;

                // Does field stores an explicit value?
                if (!(propDef.FunctionalType is PFTLink))
                {
                    var vf = CreateTableFieldValue(correspondence, propDef);
                    tableDef.AddValueField(vf);
                    field = vf;
                }
                else
                {
                    // If a property is a reference on a table, ignore it (because in relational databases only settings FKs
                    // back to owner tables). Otherwise add field of a Foreign Key.
                    if (!(propDef.FunctionalType is PFTTablePart || propDef.FunctionalType is PFTBackReferencedTable))
                    {
                        field = CreateForeignKeyField(correspondence, propDef);
                        tableDef.AddForeignKeyField((ForeignKeyField)field);
                    }
                }

                if (field is not null && field.EntityPropertyCorrespondence is not null)
                {
                    correspondence.AddPropertyCorrespondence(field.EntityPropertyCorrespondence);
                }
            }
        }
        #endregion

        #region 2. Generate descriptions for predefined inserts of data rows
        foreach (var entDef in DomainModel.AllEntityDefinitions.Values)
        {
            foreach (var pde in entDef.PredefinedEntityInstances)
            {
                var corr = (TableAndEntityCorrespondence)_tableAndSourceCorrespondences[entDef.Id];

                var pi = CreatePredefinedInsert(corr.Table, SchemaDeploymentScript);
                SchemaDeploymentScript.AddPredefinedInsert(pi);

                pi.AddFieldValue(CreateFieldValueKey(pi, (PKSingle)corr.Table.PrimaryKey, pde.Id));

                foreach (var pCorr in corr.PropertyCorrespondences)
                {
                    var valueObject = pde.PropertyValues[pCorr.PropertyDefinition.Id].ValueObject;
                    string valueObjectAsString;

                    if (valueObject is null)
                    {
                        valueObjectAsString = "NULL";
                    }
                    else if (valueObject is SDateTime)
                    {
                        var dtValue = (SDateTime)valueObject;

                        if (dtValue.UseModelRuntimeValue)
                        {
                            valueObjectAsString = "CURRENT_TIMESTAMP";
                        }
                        else
                        {
                            //TimeZoneInfo tzi = _artefactGeneratorSql.Target.Project.TimeZone;
                            //DateTime dtTimeZoneCorrected = dtValue.FixedValue.Subtract(tzi.BaseUtcOffset);
                            //valueObjectAsString = "'" + dtTimeZoneCorrected.ToString("yyyy-MM-dd HH:mm:ss") + "'";

                            valueObjectAsString = $"'{dtValue.FixedValue.ToString("yyyy-MM-dd HH:mm:ss")}'";
                        }
                    }
                    else if (valueObject is SRefObject)
                    {
                        var sref = (SRefObject)valueObject;
                        valueObjectAsString = GetValueStringForRefId(sref);
                    }
                    else if (valueObject is SGuid)
                    {
                        var sguid = (SGuid)valueObject;

                        valueObjectAsString = sguid.GenerateValueAtRunTime
                            ? GetDefaultStringRepForUniqueCodeGenerator()
                            : GetValueStringForUniqueCode(sguid.FixedValue);
                    }
                    else if (valueObject is string)
                    {
                        valueObjectAsString = GetValueStringForString((string)valueObject);
                    }
                    else if (valueObject is bool)
                    {
                        valueObjectAsString = (bool)valueObject ? "1" : "0";
                    }
                    else
                    {
                        // TODO: Make sure for all data types, if they will be correctly translated to SQL values.
                        // TODO: Need to think about a potential problem with escapes in case it will be a string literal.
                        valueObjectAsString = valueObject?.ToString() ?? string.Empty;
                    }

                    var fv = new FieldValue(pCorr.TableField, valueObjectAsString, pi);

                    pi.AddFieldValue(fv);
                }
            }
        }

        SchemaDeploymentScript.SortPredefinedInserts();
        #endregion

        #region 3. Generate FK links
        if (_supportsForeignKeyConstraints)
        {
            foreach (var srcCorr in _tableAndSourceCorrespondences.Values)
            {
                var corr = srcCorr as TableAndEntityCorrespondence;

                if (corr is null)
                {
                    continue;
                }

                foreach (var propCorr in corr.PropertyCorrespondences)
                {
                    if (propCorr.PropertyDefinition is null)
                    {
                        continue;
                    }

                    var dependentLink = propCorr.PropertyDefinition.FunctionalType as PFTDependentLink;

                    if (dependentLink is not null && dependentLink.OnDeleteAction != OnDeleteActionEnum.Ingnore)
                    {
                        var fkConstraint = new ForeignKeyConstraint(
                            corr.Table.Name,
                            GetReferencedTableName(propCorr, _tableAndSourceCorrespondences),
                            propCorr.TableField.Name,
                            dependentLink.OnDeleteAction
                        );

                        SchemaDeploymentScript.AddFkConstraint(fkConstraint);
                    }
                }
            }
        }

        SchemaDeploymentScript.SortFkConsraints();
        #endregion
    }

    public DBSchemaDomainModel(DomainModel domainModel, ArtefactGeneratorSql artefactGeneratorSql)
    {
        DomainModel = GuardRule.Forbid.Null(domainModel, nameof(domainModel));
        ArtefactGeneratorSql = GuardRule.Forbid.Null(artefactGeneratorSql, nameof(artefactGeneratorSql));
    }

    /// <summary>
    /// Get a string literal for a Entity or predefined object property
    /// </summary>
    /// <param name="value">String value of an entity of a predefined object</param>
    /// <returns>String literal adapted for a particular SQL dialect</returns>
    public virtual string GetValueStringForString(string value) { return "'" + value.Replace("'", "''").Replace("\n", "' + char(10) + '") + "'"; } // CR = char(13), LF = char(10)
}

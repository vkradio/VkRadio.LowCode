using VkRadio.LowCode.AppGen.ArtefactGenerators.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure.Config;

public class ConfigureMethod : CSMethod
{
    private static string GetPropertyName(IPropertyDefinition propertyDefinition)
    {
        var propName = propertyDefinition.GetPropertyName();

        if (propertyDefinition.FunctionalType is PFTDependentLink)
        {
            propName += "Id";
        }

        return propName;
    }

    public ConfigureMethod(EntityConfigurationClass configClass, EntityDefinition entityDefinition, ArtefactGeneratorCSharpClassic generator)
        : base(
            configClass,
            "Configure",
            null,
            ElementVisibilityClassic.Public,
            null,
            null,
            null,
            [new CSParameter("builder", new CSharpReferenceTechnicalType(true, $"EntityTypeBuilder<{entityDefinition.GetEntityName()}>", false), null)],
            false,
            false
        )
    {
        DBSchemaDomainModel? sqlSchema = null;
        TableAndSourceCorrespondence? entityTable = null;

        var bodyStrings = new List<string>();

        #region Define legacy table and id names
        if (generator.MsSqlTarget is not null)
        {
            sqlSchema = ((ArtefactGeneratorSql)generator.MsSqlTarget.ArtefactGenerator).DBSchemaMetaModel;

            entityTable = sqlSchema.TableAndSourceCorrespondences[entityDefinition.Id];

            bodyStrings.Add($"builder.ToTable(\"{entityTable.Table.Name}\");");
            bodyStrings.Add(string.Empty);
            bodyStrings.Add($"builder");
            bodyStrings.Add($"{CSharpHelper.C_TAB}.Property(x => x.Id)");
            bodyStrings.Add($"{CSharpHelper.C_TAB}.HasColumnName(\"id\");");
        }
        #endregion

        #region Configure property attrbutes
        foreach (var propertyDefinition in entityDefinition.PropertyDefinitions.Values)
        {
            var configLines = propertyDefinition.GenerateConfigLines(sqlSchema).ToList();

            if (configLines.Count != 0)
            {
                var propName = GetPropertyName(propertyDefinition);

                bodyStrings.Add($"builder");
                bodyStrings.Add($"{CSharpHelper.C_TAB}.Property(x => x.{propName})");
                bodyStrings.AddRange(configLines
                    .Select((x, i) => new { Expression = x, IsLastLine = i == configLines.Count - 1 })
                    .Select(x => $"{CSharpHelper.C_TAB}{x.Expression}{(x.IsLastLine ? ";" : string.Empty)}")
                );
            }
        }

        bodyStrings.Add(string.Empty);
        #endregion

        #region Define legacy PK constraint name
        if (entityTable is not null)
        {
            bodyStrings.Add($"builder.HasKey(x => x.Id).HasName(\"pk_{NameHelper.EncodeCSharpText(entityTable.Table.Name)}\");");
            bodyStrings.Add(string.Empty);
        }
        #endregion

        #region Define unique constraints
        var uniqueProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType.Unique)
            .ToList();

        foreach (var uProp in uniqueProps)
        {
            var propName = GetPropertyName(uProp);

            var setUxName = string.Empty;

            if (entityTable is not null)
            {
                var propField = entityTable.Table.AllFields.FirstOrDefault(x => x.EntityPropertyCorrespondence?.PropertyDefinition.Id == uProp.Id)
                    ?? throw new GeneratorException($"No table field correspondence found for property {uProp.Id} ({uProp.Names.First().Value})");

                setUxName = $".HasDatabaseName(\"ux_{NameHelper.EncodeCSharpText(entityTable.Table.Name)}_{NameHelper.EncodeCSharpText(propField.Name)}\")";
            }

            bodyStrings.Add($"builder.HasIndex(x => x.{propName}).IsUnique(){setUxName};");
        }

        if (uniqueProps.Count != 0)
        {
            bodyStrings.Add(string.Empty);
        }
        #endregion

        #region Define FK relationships
        var refProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is PFTLink)
            .ToList();

        foreach (var refProp in refProps)
        {
            if (refProp.FunctionalType is PFTDependentLink)
            {
                if (refProp.FunctionalType is PFTReferenceValue refValue)
                {
                    string? backRefPropName = null;
                    var backRefExpression = string.Empty;

                    if (refValue.RelationshipReference.BackRefTablePropertyDefinition is not null)
                    {
                        backRefPropName = refValue.RelationshipReference.BackRefTablePropertyDefinition.GetPropertyName();
                        backRefExpression = $"x => x.{backRefPropName}";
                    }

                    bodyStrings.Add("builder");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.HasOne(x => x.{refProp.GetPropertyName()})");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.WithMany({backRefExpression})");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.HasForeignKey(x => x.{refProp.GetPropertyName()}Id)");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.OnDelete(DeleteBehavior.{refValue.GenerateOnDeleteBehavior()});");
                    bodyStrings.Add(string.Empty);
                }
                else if (refProp.FunctionalType is PFTTableOwner tableOwner)
                {
                    var backRefPropName = tableOwner.RelationshipTable.PropertyDefinitionInOwner.GetPropertyName();
                    var backRefExpression = $"x => x.{backRefPropName}";

                    bodyStrings.Add("builder");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.HasOne(x => x.{refProp.GetPropertyName()})");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.WithMany({backRefExpression})");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.HasForeignKey(x => x.{refProp.GetPropertyName()}Id)");
                    bodyStrings.Add($"{CSharpHelper.C_TAB}.OnDelete(DeleteBehavior.{tableOwner.GenerateOnDeleteBehavior()});");
                    bodyStrings.Add(string.Empty);
                }
                else
                {
                    throw new NotImplementedException($"{nameof(refProp.FunctionalType)} {refProp.FunctionalType.GetType().Name} not implemented for EF Core navigation definition");
                }
            }
            else if (refProp.FunctionalType is IPFTTable refTable)
            {
                //bodyStrings.Add("builder");
                //bodyStrings.Add($"{CSharpHelper.C_TAB}.Navigation(x => x.{refProp.GetPropertyName()})");
                //bodyStrings.Add($"{CSharpHelper.C_TAB}.UsePropertyAccessMode(PropertyAccessMode.Field);");
                //bodyStrings.Add(string.Empty);
                // Don't generate navigation settings here - that will be configured globally in OnModelCreating
            }
            else
            {
                throw new GeneratorException($"Unsupported {nameof(PFTLink)} subtype of property {refProp.Id} ({refProp.Names.First().Value}): {refProp.FunctionalType.GetType().Name}");
            }    
        }

        if (bodyStrings.Count > 1 && bodyStrings[bodyStrings.Count - 1] == string.Empty)
        {
            bodyStrings = bodyStrings
                .Take(bodyStrings.Count - 1)
                .ToList();
        }

        AddBodyStrings(bodyStrings);
        #endregion
    }
}

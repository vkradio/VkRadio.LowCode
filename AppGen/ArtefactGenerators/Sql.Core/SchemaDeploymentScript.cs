using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

/// <summary>
/// Logical representation of an SQL script that creates a database
/// </summary>
public abstract class SchemaDeploymentScript
{
    protected readonly Dictionary<string, Table> _tables = [];
    protected Table[]? _tablesSorted;
    protected List<ForeignKeyConstraint> _fkConstraints = [];
    protected List<PredefinedInsert> _predefinedInserts = [];

    public SchemaDeploymentScript(DBSchemaDomainModel dbSchemaMetaModel) => DbSchemaDomainModel = GuardRule.Forbid.Null(dbSchemaMetaModel, nameof(dbSchemaMetaModel));

    /// <summary>
    /// Database scheme metamodel
    /// </summary>
    public DBSchemaDomainModel DbSchemaDomainModel { get; protected set; }

    /// <summary>
    /// Logical description of tables to be created
    /// </summary>
    public IDictionary<string, Table> Tables => _tables;

    /// <summary>
    /// Foreign key constraints
    /// </summary>
    public IReadOnlyList<ForeignKeyConstraint> FKConstraints => _fkConstraints.AsReadOnly();

    /// <summary>
    /// Logical descriptions of predifined inserted rows
    /// </summary>
    public IReadOnlyList<PredefinedInsert> PredefinedInserts => _predefinedInserts.AsReadOnly();

    public abstract string ObjectNameOpeningQuoteSymbol { get; }

    public abstract string ObjectNameClosingQuoteSymbol { get; }

    public void AddFkConstraint(ForeignKeyConstraint constraint)
    {
        GuardRule.Forbid.Null(constraint, nameof(constraint));
        GuardRule.Forbid.Expression((ForeignKeyConstraint fk) => _fkConstraints
            .Where(x => x.RefFieldName == fk.RefFieldName)
            .Where(x => x.RefTableName == fk.RefTableName)
            .Where(x => x.TableName == fk.TableName)
            .Any(),
            constraint,
            $"{nameof(constraint)} has a duplicated name: {constraint.TableName} {constraint.RefTableName} {constraint.RefFieldName}",
            nameof(constraint)
        );

        _fkConstraints.Add(constraint);
    }

    public void SortFkConsraints()
    {
        _fkConstraints = _fkConstraints
            .OrderBy(x => x.TableName)
            .ThenBy(x => x.RefFieldName)
            .ToList();
    }

    public void AddPredefinedInsert(PredefinedInsert predefinedInsert)
    {
        GuardRule.Forbid.Null(predefinedInsert, nameof(predefinedInsert));

        _predefinedInserts.Add(predefinedInsert);
    }

    public void SortPredefinedInserts()
    {
        _predefinedInserts = _predefinedInserts
            .OrderBy(x => x.Table.Name)
            .ThenBy(x => x.FieldValues[0].Value)
            .ToList();
    }

    /// <summary>
    /// Generate SQL script strings
    /// </summary>
    /// <returns>Array of SQL script strings</returns>
    public abstract string[] Generate();

    public IReadOnlyList<Table> TablesSorted
    {
        get
        {
            _tablesSorted ??= _tables
                .Values
                .OrderBy(t => t.Name)
                .ToArray();

            return _tablesSorted.AsReadOnly();
        }
    }
}

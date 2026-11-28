using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

/// <summary>
/// Abstract correspondence between a table and its prototype in a main MetaModel
/// </summary>
public abstract class TableAndSourceCorrespondence
{
    protected TableAndSourceCorrespondence(Table table, DBSchemaDomainModel dbSchemaDomainModel)
    {
        Table = GuardRule.Forbid.Null(table, nameof(table));
        DBSchemaDomainModel = GuardRule.Forbid.Null(dbSchemaDomainModel, nameof(dbSchemaDomainModel));
    }

    /// <summary>
    /// Table that has a correspondence
    /// </summary>
    public Table Table { get; protected set; }

    /// <summary>
    /// DomainModel
    /// </summary>
    public DBSchemaDomainModel DBSchemaDomainModel { get; protected set; }
}

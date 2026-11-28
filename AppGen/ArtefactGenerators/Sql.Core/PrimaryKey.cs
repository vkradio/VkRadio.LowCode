using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

public abstract class PrimaryKey
{
    public Table Table { get; protected set; }

    protected PrimaryKey(Table table)
    {
        Table = GuardRule.Forbid.Null(table, nameof(table));
    }
}

using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

public class FieldValue
{
    public FieldValue(ITableField tableField, string value, PredefinedInsert predefinedInsert)
    {
        Field = GuardRule.Forbid.Null(tableField, nameof(tableField));
        Value = GuardRule.Forbid.Null(value, nameof(value));
        PredefinedInsert = GuardRule.Forbid.Null(predefinedInsert, nameof(predefinedInsert));
    }

    public ITableField Field { get; private set; }

    public string Value { get; private set; }

    public PredefinedInsert PredefinedInsert { get; private set; }
}

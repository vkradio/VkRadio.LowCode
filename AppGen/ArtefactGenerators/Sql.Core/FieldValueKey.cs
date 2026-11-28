namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

public abstract class FieldValueKey : FieldValue
{
    protected FieldValueKey(ITableField field, string value, PredefinedInsert predefinedInsert)
        : base(field, value, predefinedInsert)
    {
    }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Field;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class TablePropertyToDeleteField : CSClassField
{
    public TablePropertyToDeleteField(TablePropertyField field)
        : base(
            field.Type,
            $"{field.PropertyDefinition.GetFieldNameToDelete()}",
            null,
            null,
            field.Visibility,
            "[]",
            field.IsStatic,
            field.AdditionalKeywords
        )
    {
    }
}

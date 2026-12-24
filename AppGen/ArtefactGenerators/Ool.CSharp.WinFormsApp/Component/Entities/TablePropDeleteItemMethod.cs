using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class TablePropDeleteItemMethod : CSMethod
{
    public TablePropDeleteItemMethod(CSClass entityClass, IPropertyDefinition propertyDefinition, NaturalLanguageEnum languageForComments)
        : base(
            entityClass,
            $"Delete{propertyDefinition.GetPropertyNameAsSingleItemOfATable()}",
            new XmlComment((languageForComments == NaturalLanguageEnum.Ru ? "Удалить " : "Delete ") + NameHelper.GetLocalNameUpperCase(propertyDefinition.NamesOfSingleItemInTable, languageForComments)),
            ElementVisibilityClassic.Public,
            null,
            null,
            [
                $"{propertyDefinition.GetFieldName()}.Remove(GuardRule.Forbid.Null({propertyDefinition.GetParamNameAsSingleItemOfATable()}, nameof({propertyDefinition.GetParamNameAsSingleItemOfATable()})));",
                string.Empty,
                $"if (!{propertyDefinition.GetFieldName()}.Any(x => x.Id == {propertyDefinition.GetParamNameAsSingleItemOfATable()}.Id))",
                "{",
                $"{CSharpHelper.C_TAB}{propertyDefinition.GetFieldNameToDelete()}.Add({propertyDefinition.GetParamNameAsSingleItemOfATable()});",
                "}"
            ],
            [new CSParameter(propertyDefinition.GetParamNameAsSingleItemOfATable(), new CSharpReferenceDomainType(true, propertyDefinition.GetEntityName()!, false))],
            false,
            false
        )
    {
    }
}

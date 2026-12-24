using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class TablePropAddItemMethod : CSMethod
{
    public TablePropAddItemMethod(CSClass entityClass, IPropertyDefinition propertyDefinition, NaturalLanguageEnum languageForComments)
        : base(
            entityClass,
            $"Add{propertyDefinition.GetPropertyNameAsSingleItemOfATable()}",
            new XmlComment((languageForComments == NaturalLanguageEnum.Ru ? "Добавить " : "Add ") + NameHelper.GetLocalNameUpperCase(propertyDefinition.NamesOfSingleItemInTable, languageForComments)),
            ElementVisibilityClassic.Public,
            null,
            null,
            [
                $"GuardRule.Forbid.Null({propertyDefinition.GetParamNameAsSingleItemOfATable()}, nameof({propertyDefinition.GetParamNameAsSingleItemOfATable()}));",
                $"GuardRule.Forbid.ZeroGuid({propertyDefinition.GetParamNameAsSingleItemOfATable()}.Id, nameof({propertyDefinition.GetParamNameAsSingleItemOfATable()}));",
                $"GuardRule.Allow.UniqueIds({propertyDefinition.GetFieldName()}.Concat([{propertyDefinition.GetParamNameAsSingleItemOfATable()}]), nameof({propertyDefinition.GetParamNameAsSingleItemOfATable()}));",
                string.Empty,
                $"{propertyDefinition.GetFieldName()}.Add({propertyDefinition.GetParamNameAsSingleItemOfATable()});"
            ],
            [new CSParameter(propertyDefinition.GetParamNameAsSingleItemOfATable(), new CSharpReferenceDomainType(true, propertyDefinition.GetEntityName()!, false))],
            false,
            false
        )
    {
    }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class TableParameter : CSParameter
{
    public TableParameter(IPropertyDefinition propertyDefinition)
        : base(
            NameHelper.NamesToCamelCase(propertyDefinition.Names),
            new CSharpReferenceTechnicalType(true, $"IEnumerable<{propertyDefinition.GetEntityClassName()}>", true),
            "null"
        )
    {
    }
}

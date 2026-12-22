using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class ValueMethodParameter : CSParameter
{
    public ValueMethodParameter(IPropertyDefinition propertyDefinition)
        : base(
            NameHelper.NamesToCamelCase(propertyDefinition.Names),
            propertyDefinition.GetCSharpType(true),
            null
        )
    {
    }
}

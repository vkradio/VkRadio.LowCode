using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class ReferenceIdMethodParameter : CSParameter
{
    public ReferenceIdMethodParameter(IPropertyDefinition propertyDefinition)
        : base(
            $"{NameHelper.NamesToCamelCase(propertyDefinition.Names)}Id",
            new CSharpValueType(TypeEnum.Guid, propertyDefinition.FunctionalType.Nullable),
            null
        )
    {
    }
}

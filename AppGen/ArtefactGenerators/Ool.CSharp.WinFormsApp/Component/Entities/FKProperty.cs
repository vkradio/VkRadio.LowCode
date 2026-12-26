using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Getter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Setter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class FKProperty : CSProperty
{
    public FKProperty(IPropertyDefinition propertyDefinition, NaturalLanguageEnum languageForComment)
        : base(
            $"{NameHelper.NamesToPascalCase(propertyDefinition.Names)}Id",
            null,
            propertyDefinition.GetEntityClassName(),
            ElementVisibilityClassic.Public,
            false,
            new CSPropertyGetterDefault(),
            new CSPropertySetterDefault(ElementVisibilityClassic.Private),
            new XmlComment((languageForComment == NaturalLanguageEnum.Ru ? "Внешний ключ на " : "Foreign Key to ") + NameHelper.GetLocalNameUpperCase(propertyDefinition.Names, languageForComment)),
            null,
            new CSharpValueType(TypeEnum.Guid, propertyDefinition.FunctionalType.Nullable),
            null
        )
    {
    }
}

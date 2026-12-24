using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Field;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class TablePropertyField : CSClassField
{
    public TablePropertyField(IPropertyDefinition propertyDefinition, NaturalLanguageEnum languageForComment)
        : base(
            new CSharpReferenceTechnicalType(true, $"List<{propertyDefinition.GetEntityName()!.ProtectReservedTypes()}>", false),
            propertyDefinition.GetFieldName(),
            null,
            new XmlComment(propertyDefinition.GetPropertyNameInNaturalLang(languageForComment)),
            ElementVisibilityClassic.Private,
            "default!",
            false,
            "readonly"
        )
    {
        PropertyDefinition = propertyDefinition;
    }

    public IPropertyDefinition PropertyDefinition { get; private set; }
}

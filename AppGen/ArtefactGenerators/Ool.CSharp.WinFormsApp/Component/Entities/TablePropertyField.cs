using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Field;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class TablePropertyField : CSClassField
{
    private static string GetFieldEntity(IPropertyDefinition propertyDefinition)
    {
        if (propertyDefinition.FunctionalType is not IPFTTable)
        {
            throw new ArgumentException($"{nameof(propertyDefinition)}.{nameof(propertyDefinition.FunctionalType)} is not of type {nameof(IPFTTable)}", nameof(propertyDefinition));
        }

        return propertyDefinition.GetEntityClassName()!;
    }

    private static XmlComment Comment(IPropertyDefinition propertyDefinition, NaturalLanguageEnum languageForComment) => new XmlComment(NameHelper.GetLocalNameUpperCase(propertyDefinition.Names, languageForComment));

    public TablePropertyField(IPropertyDefinition propertyDefinition, NaturalLanguageEnum languageForComment)
        : base(
            new CSharpReferenceTechnicalType(true, $"List<{GetFieldEntity(propertyDefinition)}>", false),
            CommonCode.GetFieldName(propertyDefinition),
            null,
            Comment(propertyDefinition, languageForComment),
            ElementVisibilityClassic.Private,
            "default!",
            false,
            "readonly"
        )
    {
        PropertyDefinition = propertyDefinition;
        EntityName = GetFieldEntity(propertyDefinition);
    }

    public IPropertyDefinition PropertyDefinition { get; private set; }

    public string EntityName { get; private set; }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Getter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Setter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class NormalPublicProperty : CSProperty
{
    private static ICSPropertyGetterOrSetter PropertyGetter(IPropertyDefinition propertyDefinition, IEnumerable<TablePropertyField> tablePropertyFields) => propertyDefinition.FunctionalType is IPFTTable
        ? new ExpressionBodyGetter(propertyDefinition, tablePropertyFields)
        : new CSPropertyGetterDefault();

    private static ICSPropertyGetterOrSetter? PropertySetter(IPropertyDefinition propertyDefinition) => propertyDefinition.FunctionalType is IPFTTable
        ? null
        : new CSPropertySetterDefault();

    private static CSharpTypeBase GetType(IPropertyDefinition propertyDefinition, IEnumerable<TablePropertyField> tablePropertyFields)
    {
        if (propertyDefinition.FunctionalType is IPFTTable)
        {
            var field = tablePropertyFields.First(x => x.PropertyDefinition.Id == propertyDefinition.Id);
            var type = new CSharpReferenceTechnicalType(true, $"IReadOnlyCollection<{field.PropertyDefinition.GetEntityName()!.ProtectReservedTypes()}>", false);
            return type;
        }
        else
        {
            return propertyDefinition.GetCSharpType(true, false, TypeHelper.C_PROTECT_RESERVED_TYPES_NAMESPACE);
        }
    }

    private static string? GetDefaultValue(IPropertyDefinition propertyDefinition)
    {
        if (propertyDefinition.FunctionalType is IPFTTable)
        {
            return null;
        }
        else
        {
            var type = propertyDefinition.GetCSharpType(true);

            return type is CSharpReferenceType && !propertyDefinition.FunctionalType.Nullable
                ? "default!"
                : null;
        }
    }

    public NormalPublicProperty(IPropertyDefinition propertyDefinition, IEnumerable<TablePropertyField> tablePropertyFields, NaturalLanguageEnum languageForComment)
        : base(
            propertyDefinition.GetPropertyName(),
            null,
            null,
            ElementVisibilityClassic.Public,
            false,
            PropertyGetter(propertyDefinition, tablePropertyFields),
            PropertySetter(propertyDefinition),
            new XmlComment(NameHelper.GetLocalNameUpperCase(propertyDefinition.Names, languageForComment)),
            null,
            GetType(propertyDefinition, tablePropertyFields),
            GetDefaultValue(propertyDefinition)
        )
    {
    }
}

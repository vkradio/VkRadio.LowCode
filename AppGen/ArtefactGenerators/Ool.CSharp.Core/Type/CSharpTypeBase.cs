using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;

public abstract class CSharpTypeBase : IFormattable
{
    protected readonly string _typeName;

    protected CSharpTypeBase(string typeName) => _typeName = GuardRule.Forbid.NullOrEmpty(typeName, nameof(typeName));

    public string TypeName => _typeName;

    public abstract string GenerateLiteral(string? format);

    public override string ToString() => ToString(null, null);

    public string ToString(string? format, IFormatProvider? formatProvider = null) => GenerateLiteral(format);

    public abstract string? DefaultValue();
}

public static class CSharpTypeExtensions
{
    public static CSharpTypeBase GetCSharpType(
        this IPropertyDefinition propertyDefinition,
        bool supportNullableRefTypes,
        bool nonValueFieldsAlwaysNullable = false,
        string? protectReservedTypesWithNamespace = null
    )
    {
        GuardRule.Forbid.Null(propertyDefinition, nameof(propertyDefinition));

        CSharpTypeBase result;

        if (propertyDefinition.FunctionalType is PFTLink pftLink)
        {
            var (entityDefinition, isTable) = pftLink.GetEntityDefinition();

            if (!isTable)
            {
                var entityClassName = entityDefinition.GetEntityClassName();

                if (!string.IsNullOrEmpty(protectReservedTypesWithNamespace))
                {
                    entityClassName = entityClassName.ProtectReservedTypes(protectReservedTypesWithNamespace);
                }

                result = new CSharpReferenceDomainType(supportNullableRefTypes, entityClassName, propertyDefinition.FunctionalType.Nullable || nonValueFieldsAlwaysNullable);
            }
            else
            {
                result = new CSharpReferenceDomainTableType(supportNullableRefTypes, propertyDefinition);
            }
        }
        else
        {
            var type = propertyDefinition.GetPredefinedType();

            result = type!.Value.IsValueType()
                ? new CSharpValueType(type.Value, propertyDefinition.FunctionalType.Nullable)
                : new CSharpReferenceTechnicalType(supportNullableRefTypes, type.Value, propertyDefinition.FunctionalType.Nullable || nonValueFieldsAlwaysNullable);
        }

        return result;
    }
}

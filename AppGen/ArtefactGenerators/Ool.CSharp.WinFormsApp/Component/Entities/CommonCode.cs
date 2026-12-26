using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public static class CommonCode
{
    public static IEnumerable<(IPropertyDefinition PropertyDefinition, CSParameter Param)> CreateNonTableParams(EntityDefinition entityDefinition) => entityDefinition
        .PropertyDefinitions
        .Values
        .Where(x => x.FunctionalType is not IPFTTable)
        .Select(x => (
            (IPropertyDefinition)x,
            x.FunctionalType is PFTDependentLink
                ? (CSParameter)new ReferenceIdMethodParameter(x)
                : new ValueMethodParameter(x)
        ));

    public static IEnumerable<string> CreateNonTablePropAssignments(IEnumerable<(IPropertyDefinition PropertyDefinition, CSParameter Param)> nonTableParams) => nonTableParams
        .Select(x =>
        {
            var propDef = x.PropertyDefinition;
            var propName = NameHelper.NamesToPascalCase(propDef.Names);

            if (propDef.FunctionalType is PFTDependentLink)
            {
                propName += "Id";
            }

            var paramName = x.Param.Name;
            var rightPart = paramName;

            if (propDef.FunctionalType is PFTDependentLink)
            {
                var orNull = propDef.FunctionalType.Nullable
                    ? string.Empty
                    : "OrNull";

                rightPart = $"GuardRule.Forbid.Zero{orNull}Guid({paramName}, nameof({paramName}))";
            }
            else if (propDef.FunctionalType is PFTString && !propDef.FunctionalType.Nullable)
            {
                rightPart = $"GuardRule.Forbid.NullOrEmpty({paramName}, nameof({paramName}))";
            }
            else if (propDef.FunctionalType is PFTDateTime)
            {
                rightPart = $"GuardRule.Allow.SqlDateRange({paramName}, nameof({paramName}))";
            }
            else if (propDef.FunctionalType is PFTMoney or PFTQuantity)
            {
                rightPart = $"GuardRule.Forbid.Negative({paramName}, nameof({paramName}))";
            }

            var assignment = $"{propName} = {rightPart};";

            return assignment;
        });

    public static string GetSingleItemOfTablePropertyName(IPropertyDefinition propertyDefinition, bool capitalizeFirstLetter = true)
    {
        if (propertyDefinition is not IPFTTable)
        {
            throw new ArgumentException($"{nameof(propertyDefinition)} {nameof(propertyDefinition.FunctionalType)} is not of {nameof(IPFTTable)} type", $"{nameof(propertyDefinition)}");
        }

        var name = NameHelper.NamesToPascalCase(propertyDefinition.NamesOfSingleItemInTable, capitalizeFirstLetter);

        return name;
    }
}

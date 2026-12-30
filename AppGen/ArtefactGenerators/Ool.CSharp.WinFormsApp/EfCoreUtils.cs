using System.Globalization;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.SystemFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp;

public static class EfCoreUtils
{
    public static (string? ValueString, bool IsClrType) GenerateCSharpCodeOfDefaultValue(IPropertyDefinition propertyDefinition)
    {
        if (propertyDefinition.DefaultValue is null && propertyDefinition.FunctionalType.DefaultValue is null)
        {
            return (null, true);
        }

        switch (propertyDefinition.FunctionalType)
        {
            case PFTString:

                string defaultValueString = (propertyDefinition.DefaultValue as string ?? propertyDefinition.FunctionalType.DefaultValue as string)!;

                return ($"{defaultValueString.EncodeCSharpText()}", true);

            case PFTBoolean:

                bool defaultValueBool = (propertyDefinition.DefaultValue as bool? ?? propertyDefinition.FunctionalType.DefaultValue as bool?)!.Value;

                return (defaultValueBool.ToString().ToLower(), true);

            case PFTDateTime:

                SDateTime defaultValueDateTime = (propertyDefinition.DefaultValue as SDateTime ?? propertyDefinition.FunctionalType.DefaultValue as SDateTime)!;

                if (defaultValueDateTime.UseModelRuntimeValue)
                {
                    return ("\"GETUTCDATE()\"", false);
                }
                else
                {
                    int
                        year = defaultValueDateTime.FixedValue.Year,
                        month = defaultValueDateTime.FixedValue.Month,
                        day = defaultValueDateTime.FixedValue.Day,
                        hour = defaultValueDateTime.FixedValue.Hour,
                        minute = defaultValueDateTime.FixedValue.Minute,
                        second = defaultValueDateTime.FixedValue.Second;

                    return ($"new DateTime({year}, {month}, {day}, {hour}, {minute}, {second}, DateTimeKind.Utc)", true);
                }

            case PFTDependentLink:

                SRefObject defaultValueRef = (propertyDefinition.DefaultValue as SRefObject ?? propertyDefinition.FunctionalType.DefaultValue as SRefObject)!;

                return ($"new Guid(\"{defaultValueRef.Key}\")", true);

            case PFTUniqueCode:

                SGuid defaultValueGuid = (propertyDefinition.DefaultValue as SGuid ?? propertyDefinition.FunctionalType.DefaultValue as SGuid)!;

                if (defaultValueGuid.GenerateValueAtRunTime)
                {
                    return ("\"NEWID()\"", false);
                }
                else
                {
                    return ($"new Guid(\"{defaultValueGuid.FixedValue}\")", true);
                }

            case PFTInteger:

                int defaultValueInt = (propertyDefinition.DefaultValue as int? ?? propertyDefinition.FunctionalType.DefaultValue as int?)!.Value;

                return (defaultValueInt.ToString(CultureInfo.InvariantCulture), true);

            case PFTDecimal:

                decimal defaultValueDecimal = (propertyDefinition.DefaultValue as decimal? ?? propertyDefinition.FunctionalType.DefaultValue as decimal?)!.Value;

                return (defaultValueDecimal.ToString("0.00m", CultureInfo.InvariantCulture), true);

            default:

                if (propertyDefinition.DefaultValue is not null || propertyDefinition.FunctionalType.DefaultValue is not null)
                {
                    throw new InvalidOperationException($"Unsupported default value for type {propertyDefinition.FunctionalType.GetType().Name}: {propertyDefinition.DefaultValue ?? propertyDefinition.FunctionalType.DefaultValue}");
                }
                else
                {
                    return (null, false);
                }
        }
    }

    public static IEnumerable<string> GenerateConfigLines(this PropertyDefinition propertyDefinition, DBSchemaDomainModel? legacySqlSchema)
    {
        if (propertyDefinition.FunctionalType is IPFTTable)
        {
            yield break;
        }

        string?
            tableName = null,
            fieldName = null;

        if (legacySqlSchema is not null)
        {
            var entityToTable = legacySqlSchema
                .TableAndSourceCorrespondences[propertyDefinition.OwnerDefinition.Id];

            tableName = entityToTable.Table.Name;

            var propertyToField = entityToTable
                .Table
                .AllFields
                .FirstOrDefault(x => x.EntityPropertyCorrespondence?.PropertyDefinition.Id == propertyDefinition.Id) ?? throw new GeneratorException($"Table field not found for property {propertyDefinition.Id} ({propertyDefinition.Names.FirstOrDefault().Value})");

            fieldName = propertyToField.Name;

            yield return $".HasColumnName(\"{NameHelper.EncodeCSharpText(fieldName)}\")";
        }

        if (!propertyDefinition.FunctionalType.Nullable)
        {
            yield return $".IsRequired()";
        }

        if (propertyDefinition.DefaultValue is not null || propertyDefinition.FunctionalType.DefaultValue is not null)
        {
            var (defaultStr, isClrType) = GenerateCSharpCodeOfDefaultValue(propertyDefinition);

            if (defaultStr is null)
            {
                throw new GeneratorException($"Unable to get a default value representation for a {nameof(PropertyDefinition)} {propertyDefinition.Id}");
            }

            var defaultName = tableName is not null && fieldName is not null
                ? $"\"df_{NameHelper.EncodeCSharpText(tableName)}_{NameHelper.EncodeCSharpText(fieldName)}\""
                : null;

            yield return defaultName is not null
                ? $".HasDefaultValue{SqlSuffix(isClrType)}({defaultStr}, {defaultName})"
                : $".HasDefaultValue{SqlSuffix(isClrType)}({defaultStr})";
        }

        if (propertyDefinition.FunctionalType is PFTString pftString &&
            pftString.MaxLength <= 4000) // > 4000 are considered as nvarchar(MAX) in a legacy schema, but that is also a default value in EF Core, so skip it
        {
            yield return $".HasMaxLength({pftString.MaxLength})";
        }

        static string SqlSuffix(bool isClrType) => isClrType ? string.Empty : "Sql";
    }

    public static string GenerateOnDeleteBehavior(this PFTDependentLink propertyFunctionalType) => propertyFunctionalType.OnDeleteAction switch
    {
        OnDeleteActionEnum.Delete => "Cascade",
        OnDeleteActionEnum.CannotDelete => "Restrict",
        OnDeleteActionEnum.Ignore => "NoAction",
        OnDeleteActionEnum.ResetToDefault => "SetDefault",
        OnDeleteActionEnum.ResetToNull => "SetNull",
        _ => throw new GeneratorException($"Unsupported {nameof(propertyFunctionalType.OnDeleteAction)}: {propertyFunctionalType.OnDeleteAction}")
    };
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public static class EntitiyPartsBuilder
{
    #region Internals
    private static string GetNameInNaturalLang(this IReadOnlyDictionary<NaturalLanguageEnum, string> names, NaturalLanguageEnum naturalLanguage, bool capitalizeFirst) => capitalizeFirst
        ? NameHelper.GetLocalNameUpperCase(names, naturalLanguage)
        : NameHelper.GetLocalNameLowerCase(names, naturalLanguage);
    #endregion

    public static string GetEntityName(this EntityDefinition entityDefinition) => GuardRule.Forbid.Null(entityDefinition, nameof(entityDefinition)).GetEntityClassName();

    public static string GetRepositoryName(this EntityDefinition entityDefinition) => $"{GetEntityName(entityDefinition)}Repository";

    public static string GetEntityNameInNaturalLang(this EntityDefinition entityDefinition, NaturalLanguageEnum naturalLanguage, bool capitalizeFirst = true) => entityDefinition.Names.GetNameInNaturalLang(naturalLanguage, capitalizeFirst);

    public static string? GetEntityName(this IPropertyDefinition propertyDefinition, bool returnNullIfNotApplicable = false) => GuardRule.Forbid.Null(propertyDefinition, nameof(propertyDefinition)).GetEntityClassName(returnNullIfNotApplicable);

    public static string GetPropertyNameInNaturalLang(this IPropertyDefinition propertyDefinition, NaturalLanguageEnum naturalLanguage, bool capitalizeFirst = true) => propertyDefinition.Names.GetNameInNaturalLang(naturalLanguage, capitalizeFirst);

    public static string GetFieldName(this IPropertyDefinition propertyDefinition) => $"_{NameHelper.NamesToCamelCase(propertyDefinition.Names)}";

    public static string GetFieldNameToDelete(this string fieldName) => $"{fieldName}ToDelete";

    public static string GetFieldNameToDelete(this IPropertyDefinition propertyDefinition) => propertyDefinition.GetFieldName().GetFieldNameToDelete();

    public static string GetPropertyName(this IPropertyDefinition propertyDefinition) => NameHelper.NamesToPascalCase(propertyDefinition.Names);

    public static string GetPropertyNameAsSingleItemOfATable(this IPropertyDefinition propertyDefinition) => NameHelper.NamesToPascalCase(propertyDefinition.NamesOfSingleItemInTable);

    public static string GetParamNameAsSingleItemOfATable(this IPropertyDefinition propertyDefinition) => NameHelper.NamesToCamelCase(propertyDefinition.NamesOfSingleItemInTable);
}

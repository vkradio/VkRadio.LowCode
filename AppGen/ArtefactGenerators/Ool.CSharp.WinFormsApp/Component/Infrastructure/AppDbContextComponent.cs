using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Getter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Setter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure;

public class AppDbContextComponent : CSComponentWMainClass
{
    private static string GenerateClassName(DataPackage dataPackage) => $"{NameHelper.NamesToPascalCase(dataPackage.ParentPackage.ParentPackage.DomainModel.Names)}DbContext";

    public AppDbContextComponent(DomainModel domainModel, DataPackage package, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(package, $"{GenerateClassName(package)}.cs")
    {
        GuardRule.Forbid.Null(domainModel, nameof(domainModel));

        var className = GenerateClassName(package);

        _systemUsings.Add("Microsoft.EntityFrameworkCore");
        _systemUsings.Add($"{package.ParentPackage.ParentPackage.BaseProject.RootNamespace}.Entities");
        _systemUsings.Add("System");
        _systemUsings.Add("System.Linq");
        _systemUsings.Add("System.Reflection");

        var mainClass = new CSClass(
            className,
            this,
            null,
            "DbContext",
            false
        );
        AddClass(mainClass, true);

        var ctor = new CSConstructor(
            mainClass,
            null,
            ElementVisibilityClassic.Public,
            ": base(options)",
            null,
            [new CSParameter("options", new CSharpReferenceTechnicalType(true, $"DbContextOptions<{className}>", false))],
            false,
            false
        );
        mainClass.AddConstructor(ctor);

        var methodOnModelCreating = new CSMethod(
            mainClass,
            "OnModelCreating",
            null,
            ElementVisibilityClassic.Protected,
            null,
            "override",
            [
                "base.OnModelCreating(modelBuilder);",
                string.Empty,
                "modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());",
                string.Empty,
                "SanitizeSqlServerCascadePaths(modelBuilder);",
                "ConfigureCollectionBackingFields(modelBuilder);"
            ],
            [new CSParameter("modelBuilder", new CSharpReferenceTechnicalType(true, "ModelBuilder", false))],
            false,
            false
        );
        mainClass.AddMethod(methodOnModelCreating);

        var methodSanitizeSqlServerCascadePaths = new CSMethod(
            mainClass,
            "SanitizeSqlServerCascadePaths",
            null,
            ElementVisibilityClassic.Private,
            null,
            null,
            [
                "var cascadingBehaviors = new[] { DeleteBehavior.Cascade, DeleteBehavior.SetNull };",
                string.Empty,
                "foreach (var entityType in modelBuilder.Model.GetEntityTypes())",
                "{",
                $"{CSharpHelper.C_TAB}// Group cascading FKs on this table by their target (principal) table",
                $"{CSharpHelper.C_TAB}var cascadingFksByPrincipal = entityType.GetForeignKeys()",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}.Where(fk => cascadingBehaviors.Contains(fk.DeleteBehavior))",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}.GroupBy(fk => fk.PrincipalEntityType);",
                string.Empty,
                $"{CSharpHelper.C_TAB}foreach (var group in cascadingFksByPrincipal)",
                $"{CSharpHelper.C_TAB}{{",

                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}var isSelfReferencing = group.Key == entityType;",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}var hasMultiplePathsToSamePrincipal = group.Count() > 1;",
                string.Empty,
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}if (isSelfReferencing || hasMultiplePathsToSamePrincipal)",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{{",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}foreach (var fk in group)",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{{",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}fk.DeleteBehavior = fk.DeleteBehavior == DeleteBehavior.SetNull",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}? DeleteBehavior.ClientSetNull",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}: DeleteBehavior.ClientCascade;",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}}}",
                $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}}}",
                $"{CSharpHelper.C_TAB}}}",
                "}"
            ],
            [new CSParameter("modelBuilder", new CSharpReferenceTechnicalType(true, "ModelBuilder", false))],
            true,
            false
        );
        mainClass.AddMethod(methodSanitizeSqlServerCascadePaths);

        var methodConfigureCollectionBackingFields = new CSMethod(
            mainClass,
            "ConfigureCollectionBackingFields",
            null,
            ElementVisibilityClassic.Private,
            null,
            null,
            [
                "foreach (var navigation in modelBuilder.Model.GetEntityTypes()",
                $"{CSharpHelper.C_TAB}.SelectMany(e => e.GetNavigations())",
                $"{CSharpHelper.C_TAB}.Where(n => n.IsCollection && n.FieldInfo is not null))",
                "{",
                $"{CSharpHelper.C_TAB}navigation.SetPropertyAccessMode(PropertyAccessMode.Field);",
                "}"
            ],
            [new CSParameter("modelBuilder", new CSharpReferenceTechnicalType(true, "ModelBuilder", false))],
            true,
            false
        );
        mainClass.AddMethod(methodConfigureCollectionBackingFields);

        var methodConfigureConventions = new CSMethod(
            mainClass,
            "ConfigureConventions",
            null,
            ElementVisibilityClassic.Protected,
            null,
            "override",
            [
                "configurationBuilder.Properties<decimal>().HavePrecision(10, 2);",
                "configurationBuilder.Properties<DateTime>().HaveColumnType(\"datetime\");"
            ],
            [new CSParameter("configurationBuilder", new CSharpReferenceTechnicalType(true, "ModelConfigurationBuilder", false))],
            false,
            false
        );
        mainClass.AddMethod(methodConfigureConventions);

        foreach (var entityName in domainModel
            .AllEntityDefinitions
            .Values
            .Select(x => x.GetEntityClassName())
            .OrderBy(x => x))
        {
            var dbSetProperty = new CSProperty(
                entityName.Pluralize(),
                null,
                entityName,
                ElementVisibilityClassic.Public,
                false,
                new CSPropertyGetterDefault(),
                new CSPropertySetterDefault(),
                null,
                null,
                new CSharpReferenceTechnicalType(true, $"DbSet<{entityName.ProtectReservedTypes()}>", false),
                "default!"
            );
            mainClass.AddProperty(dbSetProperty);
        }
    }
}

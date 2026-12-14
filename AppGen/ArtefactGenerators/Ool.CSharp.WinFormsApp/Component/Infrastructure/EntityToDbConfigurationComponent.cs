using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure;

public class EntityToDbConfigurationComponent : CSComponentWMainClass
{
    private static string GenerateClassName(EntityDefinition entityDefinition) => $"{entityDefinition.GetEntityClassName()}Configuration";

    public EntityToDbConfigurationComponent(ConfigPackage package, EntityDefinition entityDefinition, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(package, $"{GenerateClassName(GuardRule.Forbid.Null(entityDefinition, nameof(entityDefinition)))}.cs")
    {
        var className = GenerateClassName(entityDefinition);
        var entityClassName = entityDefinition.GetEntityClassName();

        _systemUsings.Add("Microsoft.EntityFrameworkCore");
        _systemUsings.Add("Microsoft.EntityFrameworkCore.Metadata.Builders");
        _systemUsings.Add($"{package.ParentPackage.ParentPackage.ParentPackage.BaseProject.RootNamespace}.Entities");

        var mainClass = new CSClass(
            className,
            this,
            null,
            $"IEntityTypeConfiguration<{entityClassName}>",
            true
        );
        AddClass(mainClass, true);

        var methodConfigure = new CSMethod(
            mainClass,
            "Configure",
            null,
            ElementVisibilityClassic.Public,
            null,
            null,
            null,
            [new CSParameter("builder", new CSharpReferenceTechnicalType(true, $"EntityTypeBuilder<{entityClassName}>", false))],
            false,
            false
        );
        mainClass.AddMethod(methodConfigure);

        var useLegacyDbNames = package.ParentPackage.ParentPackage.ParentPackage.Generator.MsSqlTarget is not null;
    }
}

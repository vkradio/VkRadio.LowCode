using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;
using VkRadio.LowCode.AppGen.Domain;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure.Config;

public class EntityConfigurationComponent : CSComponentWMainClass
{
    public EntityConfigurationComponent(ConfigPackage package, EntityDefinition entityDefinition)
        : base(package, $"{entityDefinition.GetEntityName()}Configuration.cs")
    {
        AddSystemUsing("Microsoft.EntityFrameworkCore");
        AddSystemUsing("Microsoft.EntityFrameworkCore.Metadata.Builders");
        AddSystemUsing("System");
        AddSystemUsing($"{package.ParentPackage.ParentPackage.ParentPackage.BaseProject.RootNamespace}.Entities");

        var configClass = new EntityConfigurationClass(this, entityDefinition, package.ParentPackage.ParentPackage.ParentPackage.Generator.PreferNaturalLanguageForComments);
        AddClass(configClass);
    }

    public new ConfigPackage Package => (ConfigPackage)(base.Package ?? throw new InvalidOperationException($"{nameof(base.Package)} not set"));
}

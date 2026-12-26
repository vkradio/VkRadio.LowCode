using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;
using VkRadio.LowCode.AppGen.Domain;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure;

public class EntityRepositoryComponent : CSComponentWMainClass
{
    public EntityRepositoryComponent(RepositoriesPackage package, EntityDefinition entityDefinition)
        : base(package, $"{entityDefinition.GetRepositoryName()}.cs")
    {
        AddSystemUsing("Microsoft.EntityFrameworkCore");
        AddSystemUsing($"{package.ParentPackage.ParentPackage.ParentPackage.BaseProject.RootNamespace}.Entities");
        AddSystemUsing($"{package.ParentPackage.ParentPackage.ParentPackage.BaseProject.RootNamespace}.Interfaces.Repositories");
        AddSystemUsing("System.Linq");
        AddSystemUsing("System.Threading");
        AddSystemUsing("VkRadio.Patterns.Repository.EfCore");

        var configClass = new EntityRepositoryClass(this, entityDefinition, package.ParentPackage.ParentPackage.ParentPackage.Generator.PreferNaturalLanguageForComments);
        AddClass(configClass);
    }

    public new RepositoriesPackage Package => (RepositoriesPackage)(base.Package ?? throw new InvalidOperationException($"{nameof(base.Package)} not set"));
}

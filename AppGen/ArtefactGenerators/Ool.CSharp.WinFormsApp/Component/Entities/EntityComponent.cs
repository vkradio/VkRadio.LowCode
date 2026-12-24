using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package;
using VkRadio.LowCode.AppGen.Domain;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class EntityComponent : CSComponentWMainClass
{
    public EntityComponent(EntitiesPackage package, EntityDefinition entityDefinition)
        : base(package, $"{entityDefinition.GetEntityName()}.cs")
    {
        var entityClass = new EntityClass(this, entityDefinition, package.ParentPackage.ParentPackage.Generator.PreferNaturalLanguageForComments);
        AddClass(entityClass);
    }

    public new EntitiesPackage Package => (EntitiesPackage)(base.Package ?? throw new InvalidOperationException($"{nameof(base.Package)} not set"));
}

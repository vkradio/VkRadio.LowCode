using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure.Config;

public class EntityConfigurationClass : CSClass
{
    public EntityConfigurationClass(EntityConfigurationComponent component, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComments)
        : base(
            $"{entityDefinition.GetEntityName()}Configuration",
            component,
            null,
            $"IEntityTypeConfiguration<{entityDefinition.GetEntityName()}>",
            false
        )
    {
        var configureMethod = new ConfigureMethod(this, entityDefinition, component.Package.ParentPackage.ParentPackage.ParentPackage.Generator);
        AddMethod(configureMethod);
    }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure.Config;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;

public class ConfigPackage : CSharpCodePackage
{
    private const string c_packageName = "Config";

    public ConfigPackage(DataPackage parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        foreach (var entityDef in parentPackage.ParentPackage.ParentPackage.DomainModel.AllEntityDefinitions.Values)
        {
            var configComponent = new EntityConfigurationComponent(this, entityDef);
            AddComponent(configComponent);
        }

        ComponentGenerationContext = new ModernComponentGenerationContext(fileScopedNamespace: true);
    }

    public new DataPackage ParentPackage => (DataPackage)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

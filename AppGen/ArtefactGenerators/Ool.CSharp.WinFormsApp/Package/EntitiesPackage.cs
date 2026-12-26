using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package;

public class EntitiesPackage : CSharpCodePackage
{
    private const string c_packageName = "Entities";

    public EntitiesPackage(CSharpProjectBase parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage.RootNamespace, parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        ComponentGenerationContext = new ModernComponentGenerationContext(true);

        foreach (var kv in parentPackage.ParentPackage.Generator.DomainModel.AllEntityDefinitions)
        {
            var entityComponent = new EntityComponent(this, kv.Value);

            _components.Add(entityComponent.Name, entityComponent);
        }
    }

    public new CSharpProjectBase ParentPackage => (CSharpProjectBase)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

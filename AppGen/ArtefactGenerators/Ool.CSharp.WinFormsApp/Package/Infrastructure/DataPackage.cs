using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;

public class DataPackage : CSharpCodePackage
{
    private const string c_packageName = "Data";

    public DataPackage(CSharpProjectInfrastructure parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage.RootNamespace, parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        ConfigPackage = new ConfigPackage(this, preferNaturalLanguageForComments, uiLanguage);

        RepositoriesPackage = new RepositoriesPackage(this, preferNaturalLanguageForComments, uiLanguage);

        _subpackages.Add(ConfigPackage.Name, ConfigPackage);
        _subpackages.Add(RepositoriesPackage.Name, RepositoriesPackage);

        AppDbContextComponent = new AppDbContextComponent(parentPackage.ParentPackage.DomainModel, this, preferNaturalLanguageForComments, uiLanguage);

        _components.Add(AppDbContextComponent.Name, AppDbContextComponent);

        ComponentGenerationContext = new ModernComponentGenerationContext(fileScopedNamespace: true);
    }

    public ConfigPackage ConfigPackage { get; private set; }

    public RepositoriesPackage RepositoriesPackage { get; private set; }

    public AppDbContextComponent AppDbContextComponent { get; private set; }

    public new CSharpProjectInfrastructure ParentPackage => (CSharpProjectInfrastructure)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

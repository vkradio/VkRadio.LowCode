using VkRadio.LowCode.AppGen.Domain.Names;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;

public class ConfigPackage : PackNS.Package
{
    private const string c_packageName = "Config";

    public ConfigPackage(DataPackage parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
    }

    public new DataPackage ParentPackage => (DataPackage)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.DotNetVersions;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Properties;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public class PropertiesPackageBase : PropertiesPackageAbstract
{
    public PropertiesPackageBase(CSharpProjectBase project)
        : base(project)
    {
        if (!project.ParentPackage.Generator.DotNetVersion.IsModern())
        {
            base.AssemblyInfo = new AssemblyInfoBase(this);
            _components.Add(base.AssemblyInfo.Name, base.AssemblyInfo);
        }
    }

    public new CSharpProjectBase ParentPackage => (CSharpProjectBase)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));

    public new AssemblyInfoBase? AssemblyInfo => (AssemblyInfoBase?)base.AssemblyInfo;
}

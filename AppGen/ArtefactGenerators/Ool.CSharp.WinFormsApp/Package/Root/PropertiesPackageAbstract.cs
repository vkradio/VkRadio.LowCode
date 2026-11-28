using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Properties;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public abstract class PropertiesPackageAbstract : PackNS.Package
{
    protected const string c_packageName = "Properties";

    public PropertiesPackageAbstract(CSharpProjectAbstract project)
        : base(project, c_packageName, Path.Combine(project.FullPath, c_packageName))
    {
        Resources = new Resources(this);
        _components.Add(Resources.Name, Resources);

        ResourcesDesigner = new ResourcesDesigner(this);
        _components.Add(ResourcesDesigner.Name, ResourcesDesigner);
    }

    public new CSharpProjectAbstract ParentPackage => (CSharpProjectAbstract)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));

    public AssemblyInfoAbstract? AssemblyInfo { get; protected set; }

    public Resources Resources { get; private set; }

    public ResourcesDesigner ResourcesDesigner { get; private set; }
}

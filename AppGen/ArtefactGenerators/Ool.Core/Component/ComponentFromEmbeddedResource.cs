using System.Reflection;
using VkRadio.Patterns.Guards;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

public class ComponentFromEmbeddedResource : Component
{
    private readonly string _resourceName;

    private readonly string _namespaceName;

    public ComponentFromEmbeddedResource(PackNS.Package package, string name, string namespaceName)
        : this(package, name, name, namespaceName)
    {
    }

    public ComponentFromEmbeddedResource(PackNS.Package package, string name, string resourceName, string namespaceName)
        : base(package, name, null, false)
    {
        _resourceName = GuardRule.Forbid.NullOrEmpty(resourceName, nameof(resourceName));
        _namespaceName = GuardRule.Forbid.NullOrEmpty(namespaceName, nameof(namespaceName));
    }

    public override void GenerateComponent(IComponentGenerationContext? generationContext)
    {
        if (File.Exists(FullPath))
        {
            File.Delete(FullPath);
        }

        var assembly = Assembly.GetExecutingAssembly();

        using var src = assembly.GetManifestResourceStream($"{_namespaceName}.{_resourceName}")!;
        using var dest = File.Create(FullPath);
        src.CopyTo(dest);
    }
}

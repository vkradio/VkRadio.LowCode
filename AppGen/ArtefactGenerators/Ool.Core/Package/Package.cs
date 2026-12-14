using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.Patterns.Guards;
using CompNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

/// <summary>
/// Source code package
/// </summary>
public abstract class Package
{
    protected string _name = default!;

    protected readonly Dictionary<string, Package> _subpackages = [];
    
    protected readonly Dictionary<string, CompNS.Component> _components = [];

    protected Package(Package? parentPackage, string name, string fullPath)
    {
        ParentPackage = parentPackage;
        _name = GuardRule.Forbid.NullOrEmpty(name, nameof(name));
        FullPath = GuardRule.Forbid.NullOrEmpty(fullPath, nameof(fullPath));
    }

    /// <summary>
    /// Parent package (can be missing, if the current package is a root-level package)
    /// </summary>
    public Package? ParentPackage { get; protected set; }

    /// <summary>
    /// Subpackages
    /// </summary>
    public IReadOnlyDictionary<string, Package> Subpackages => _subpackages.AsReadOnly();

    /// <summary>
    /// Inner components (source code files)
    /// </summary>
    public IReadOnlyDictionary<string, CompNS.Component> Components => _components.AsReadOnly();

    /// <summary>
    /// Full path to a package directory
    /// </summary>
    public string FullPath { get; protected set; }

    /// <summary>
    /// Package name
    /// </summary>
    public string Name
    {
        get => _name;
        
        set
        {
            _name = value;
            FullPath = Path.Combine((ParentPackage ?? throw new InvalidOperationException($"{nameof(ParentPackage)} not set")).FullPath, Name);
        }
    }

    public virtual IComponentGenerationContext? ComponentGenerationContext { get; protected set; }

    public void AddSubpackage(Package package)
    {
        GuardRule.Forbid.Null(package, nameof(package));
        GuardRule.Forbid.Expression((Package pak) => _subpackages.Any(x => x.Key == pak.Name), package, $"{nameof(package)} has duplicate value: {package.Name}", nameof(package));

        _subpackages.Add(package.Name, package);
    }

    public void AddComponent(CompNS.Component component)
    {
        GuardRule.Forbid.Null(component, nameof(component));
        GuardRule.Forbid.Expression((CompNS.Component comp) => _components.Any(x => x.Key == comp.Name), component, $"{nameof(component)} has duplicate value: {component.Name}", nameof(component));

        _components.Add(component.Name, component);
    }

    public virtual void GeneratePackage()
    {
        if (!Directory.Exists(FullPath))
        {
            Directory.CreateDirectory(FullPath);
        }

        foreach (var component in _components.Values)
        {
            component.GenerateComponent(ComponentGenerationContext);
        }

        foreach (var subpackage in _subpackages.Values)
        {
            subpackage.GeneratePackage();
        }
    }
}

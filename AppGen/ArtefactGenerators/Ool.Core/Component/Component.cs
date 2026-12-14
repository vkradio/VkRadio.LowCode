using VkRadio.LowCode.AppGen.Domain;
using VkRadio.Patterns.Guards;
using ClassNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Class;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

/// <summary>
/// Component (source code file)
/// </summary>
public abstract class Component
{
    protected string _name;

    protected readonly Dictionary<string, ClassNS.Class> _classes = [];

    protected Component(PackNS.Package package, string name, EntityDefinition? entityDefinition = null, bool doNotOverwriteIfAlreadyExists = false)
    {
        Package = GuardRule.Forbid.Null(package, nameof(package));
        _name = GuardRule.Forbid.NullOrEmpty(name, nameof(name));
        EntityDefinition = entityDefinition;
        FullPath = Path.Combine(package.FullPath, _name);
        DoNotOverwriteIfAlreadyExists = doNotOverwriteIfAlreadyExists;
    }

    /// <summary>
    /// Owning package
    /// </summary>
    public PackNS.Package Package { get; set; }

    /// <summary>
    /// Full path to a component file
    /// </summary>
    public string FullPath { get; protected set; }

    /// <summary>
    /// Do not owerwrite component, if it already exists (helpful for manually edited files)
    /// </summary>
    public bool DoNotOverwriteIfAlreadyExists { get; protected set; }

    /// <summary>
    /// Component (file) name
    /// </summary>
    public string Name
    {
        get => _name;
        
        set
        {
            _name = value;
            FullPath = Path.Combine(Package.FullPath, _name);
        }
    }

    /// <summary>
    /// Component name without file extension
    /// </summary>
    public string NameWOExtension
    {
        get
        {
            var nameParts = _name.Split(['.']);
            var result = string.Empty;

            for (var i = 0; i < nameParts.Length - 1; i++)
            {
                if (result != string.Empty)
                {
                    result += ".";
                }

                result += nameParts[i];
            }

            return result;
        }
    }

    /// <summary>
    /// Containg classes
    /// </summary>
    public IReadOnlyDictionary<string, ClassNS.Class> Classes => _classes.AsReadOnly();

    /// <summary>
    /// Corresponding Entity definition
    /// </summary>
    public EntityDefinition? EntityDefinition { get; set; }

    public void AddClass(ClassNS.Class addClass)
    {
        GuardRule.Forbid.Null(addClass, nameof(addClass));
        GuardRule.Forbid.Expression((ClassNS.Class cls) => _classes.Any(x => x.Key == cls.Name), addClass, $"Class with same name ({addClass.Name}) already exists in a component {Name}", nameof(addClass));

        _classes.Add(addClass.Name, addClass);
    }

    public abstract void GenerateComponent(IComponentGenerationContext? generationContext);
}

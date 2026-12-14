using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

public abstract class NamespacedPackage : Package
{
    protected List<string> _namespaceFragments;

    protected NamespacedPackage(NamespacedPackage parentPackage, string name, string fullPath)
        : base(parentPackage, name, fullPath)
    {
        RootNamespace = parentPackage.RootNamespace;
        _namespaceFragments = [.. parentPackage._namespaceFragments, name];
    }

    protected NamespacedPackage(string rootNamespace, Package parentPackage, string name, string fullPath)
        : base(parentPackage, name, fullPath)
    {
        RootNamespace = GuardRule.Forbid.NullOrWhiteSpace(rootNamespace, nameof(rootNamespace));
        _namespaceFragments = [RootNamespace, name];
    }

    public abstract string Namespace { get; }

    public string RootNamespace { get; protected set; }
}

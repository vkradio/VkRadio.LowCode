using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;

public abstract class CSharpCodePackage : NamespacedPackage
{
    protected CSharpCodePackage(NamespacedPackage parentPackage, string name, string fullPath)
        : base(parentPackage, name, fullPath)
    {
    }

    protected CSharpCodePackage(string rootNamespace, Package parentPackage, string name, string fullPath)
        : base(rootNamespace, parentPackage, name, fullPath)
    {
    }

    public override string Namespace => string.Join(".", _namespaceFragments);
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.Patterns.Guards;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

public class CSComponentWMainClass : CSComponent
{
    private CSClass? _mainClass;

    public CSComponentWMainClass(CSharpCodePackage package, string name)
        : base(package, name)
    {
    }

    public CSComponentWMainClass(string rootNamespace, PackNS.Package package, string name)
        : base(rootNamespace, package, name)
    {

    }

    public CSClass MainClass => _mainClass ?? throw new InvalidOperationException($"Main class for component {Name} not set");

    public void AddClass(CSClass cSharpClass, bool isMain)
    {
        GuardRule.Forbid.Null(cSharpClass, nameof(cSharpClass));
        GuardRule.Forbid.Expression((CSClass cls) => _classes.Any(x => x.Key == cls.Name), cSharpClass, $"Class {cSharpClass.Name} already exists in the component {Name}", nameof(cSharpClass));

        _classes.Add(cSharpClass.Name, cSharpClass);

        if (isMain)
        {
            _mainClass = cSharpClass;
        }
    }
}

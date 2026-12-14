using System.Text;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.Patterns.Guards;
using CompNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

public class CSComponent : CompNS.Component
{
    private void AddUsing(string usingName, bool toSystem, string paramName)
    {
        GuardRule.Forbid.NullOrEmpty(usingName, paramName);
        GuardRule.Forbid.Expression((string us) => (toSystem ? _systemUsings : _userUsings).Any(x => x == us), usingName, $"{paramName} already exists in the component {Name}");

        (toSystem ? _systemUsings : _userUsings).Add(usingName);
    }

    protected readonly List<string> _systemUsings;

    protected readonly List<string> _userUsings;

    protected CSComponent(PackNS.Package package, string namespaceName, string name, List<string>? systemUsings, List<string>? userUsings)
        : base(package, name)
    {
        Namespace = GuardRule.Forbid.NullOrWhiteSpace(namespaceName, nameof(namespaceName));
        _systemUsings = systemUsings ?? [];
        _userUsings = userUsings ?? [];
    }

    public CSComponent(CSharpCodePackage package, string name, List<string>? systemUsings = null, List<string>? userUsings = null)
        : this(package, package.Namespace, name, systemUsings, userUsings)
    {
    }

    public CSComponent(string rootNamespace, PackNS.Package package, string name, List<string>? systemUsings = null, List<string>? userUsings = null)
        : this(package, rootNamespace, name, systemUsings, userUsings)
    {
    }

    public void AddSystemUsing(string systemUsing) => AddUsing(systemUsing, true, nameof(systemUsing));

    public void AddUserUsing(string userUsing) => AddUsing(userUsing, false, nameof(userUsing));

    public override void GenerateComponent(IComponentGenerationContext? generationContext)
    {
        var text = new List<string>();

        foreach (var sysUsing in _systemUsings)
        {
            text.Add(string.Format("using {0};", sysUsing));
        }

        if (_systemUsings.Count != 0 && _userUsings.Count != 0)
        {
            text.Add(string.Empty);
        }

        foreach (var usrUsing in _userUsings)
        {
            text.Add(string.Format("using {0};", usrUsing));
        }

        if (_systemUsings.Count != 0 || _userUsings.Count != 0)
        {
            text.Add(string.Empty);
        }

        var fileScopedNamespace = generationContext is FileScopedNamespaceGenerationContext genContext && genContext.FileScopedNamespace;

        text.Add($"namespace {Namespace}{(fileScopedNamespace ? ";" : string.Empty)}");
        text.Add(fileScopedNamespace ? string.Empty : "{");

        foreach (var cls in Classes.Values)
        {
            text.AddRange(cls.GenerateText(generationContext));
            text.Add(string.Empty);
        }

        if (Classes.Count != 0)
        {
            text.RemoveAt(text.Count - 1);
        }

        if (!fileScopedNamespace)
        {
            text.Add("}");
        }

        text.Add(string.Empty);

        using var sw = new StreamWriter(FullPath, false, new UTF8Encoding(true));

        foreach (var str in text)
        {
            sw.WriteLine(str);
        }
    }

    public IReadOnlyList<string> SystemUsings => _systemUsings.AsReadOnly();

    public IReadOnlyList<string> UserUsings => _userUsings.AsReadOnly();

    public string Namespace { get; protected set; }
}

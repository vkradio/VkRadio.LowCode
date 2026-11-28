using System.Text;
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

    protected readonly List<string> _systemUsings = [];

    protected readonly List<string> _userUsings = [];

    public CSComponent(PackNS.Package package, string name, string namespaceName, List<string>? systemUsings = null, List<string>? userUsings = null)
        : base(package, name)
    {
        Namespace = GuardRule.Forbid.NullOrEmpty(namespaceName, nameof(namespaceName));
        _systemUsings = systemUsings ?? new List<string>();
        _userUsings = userUsings ?? new List<string>();
    }

    public void AddSystemUsing(string systemUsing) => AddUsing(systemUsing, true, nameof(systemUsing));

    public void AddUserUsing(string userUsing) => AddUsing(userUsing, false, nameof(userUsing));

    public override void GenerateComponent()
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

        text.Add("namespace " + Namespace);
        text.Add("{");

        foreach (var cls in Classes.Values)
        {
            text.AddRange(cls.GenerateText());
            text.Add(string.Empty);
        }

        if (Classes.Count != 0)
        {
            text.RemoveAt(text.Count - 1);
        }

        text.Add("}");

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

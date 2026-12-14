using System.Text;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

/// <summary>
/// Component with a predefined code content
/// </summary>
public class ComponentWPredefinedCode : Component
{
    protected readonly List<string> _predefinedCode;

    public ComponentWPredefinedCode(PackNS.Package package, string name, List<string>? predefinedCode = null)
        : base(package, name, null, false)
    {
        _predefinedCode = predefinedCode is not null
            ? new List<string>(predefinedCode)
            : new List<string>();
    }

    public IReadOnlyList<string> PredefinedCode => _predefinedCode.AsReadOnly();

    public bool EmitUtf8Bom { get; set; }

    public bool LastLineWNewLine { get; set; } = true;

    public void AppendPredefinedCodeLine(string? codeLine) => _predefinedCode.Add(codeLine ?? string.Empty);

    public void AppendPredefinedCode(IEnumerable<string>? codeLines) => _predefinedCode.AddRange(codeLines ?? Enumerable.Empty<string>());

    public override void GenerateComponent(IComponentGenerationContext? generationContext)
    {
        if (!(DoNotOverwriteIfAlreadyExists && File.Exists(FullPath)))
        {
            using var sw = new StreamWriter(FullPath, false, new UTF8Encoding(EmitUtf8Bom));

            for (var i = 0; i <= _predefinedCode.Count - 1; i++)
            {
                sw.Write(_predefinedCode[i]);

                if (LastLineWNewLine || i != _predefinedCode.Count - 1)
                {
                    sw.WriteLine();
                }
            }
        }
    }
}

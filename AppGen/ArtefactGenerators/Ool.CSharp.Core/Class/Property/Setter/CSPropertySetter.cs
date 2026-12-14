namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Setter;

public class CSPropertySetter : ICSPropertyGetterOrSetter
{
    protected bool _useModify = true;

    protected string GetCorrespondingName() =>
        Property.CorrespondingPropertyOrField?.Name
        ?? throw new InvalidOperationException($"No {nameof(Property.CorrespondingPropertyOrField)} set for a Property {Property.Name}");

    public CSPropertySetter(CSProperty property)
        : this(property, true, true)
    {
    }

    public CSPropertySetter(CSProperty property, bool singleLineHint, bool useModify)
    {
        Property = property;
        SingleLine = singleLineHint;
        _useModify = useModify;
    }

    protected virtual string GenerateLineModify() => "Modify();";

    protected virtual string[] GenerateLinesSetValue() => [$"{GetCorrespondingName()} = value;"];

    public CSProperty Property { get; set; }

    public bool SingleLine { get; set; } = true;

    public virtual IEnumerable<string> GenerateText()
    {
        var text = new List<string>();

        var modify = _useModify ? GenerateLineModify() + " " : string.Empty;

        if (SingleLine)
        {
            var line = $"set {{ {modify}{string.Join(" ", GenerateLinesSetValue())} }}";
            text.Add(line);
        }
        else
        {
            text.Add("set");
            text.Add("{");
            text.Add("    " + modify.Substring(0, modify.Length - 1));

            var setLines = GenerateLinesSetValue();

            foreach (var setLine in setLines)
            {
                text.Add("    " + setLine);
            }

            text.Add("}");
        }

        return text;
    }
}

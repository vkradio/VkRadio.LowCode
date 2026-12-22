using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Class;

/// <summary>
/// Abstract method of a class
/// </summary>
public abstract class Method
{
    protected Dictionary<string, ParameterSimple> _params = [];

    protected readonly List<string> _bodyStrings = [];

    protected Method(
        Class owningClass,
        string name,
        AbstractDocComment? docComment = null,
        ElementVisibilityAbstract? visibility = null,
        IEnumerable<string>? bodyStrings = null,
        IEnumerable<ParameterSimple>? parameters = null,
        bool isStatic = false,
        bool hintSingleLine = false
    )
    {
        Class = GuardRule.Forbid.Null(owningClass, nameof(owningClass));
        Name = GuardRule.Forbid.NullOrEmpty(name, nameof(name));
        DocComment = docComment;
        Visibility = visibility ?? ElementVisibilityClassic.Public;
        IsStatic = isStatic;
        _params = (parameters ?? []).ToDictionary(x => x.Name, x => x);
        _bodyStrings = (bodyStrings ?? []).ToList();
        HintSingleLineBody = hintSingleLine;
    }

    protected abstract string[] GenerateTextConcrete(IComponentGenerationContext? generationContext);

    /// <summary>
    /// Owning class
    /// </summary>
    public Class Class { get; protected set; }

    /// <summary>
    /// DocComment
    /// </summary>
    public AbstractDocComment? DocComment { get; protected set; }

    /// <summary>
    /// Method visibility
    /// </summary>
    public ElementVisibilityAbstract Visibility { get; protected set; }

    /// <summary>
    /// Whether a method is static
    /// </summary>
    public bool IsStatic { get; protected set; }

    /// <summary>
    /// Method name
    /// </summary>
    public string Name { get; protected set; }

    /// <summary>
    /// Parameters (key - name, value - the parameter)
    /// </summary>
    public IReadOnlyDictionary<string, ParameterSimple> Params => _params.AsReadOnly();

    /// <summary>
    /// Method body strings
    /// </summary>
    public IReadOnlyList<string> BodyStrings => _bodyStrings.AsReadOnly();

    /// <summary>
    /// Should generate method body as a single line with its name
    /// </summary>
    public bool HintSingleLineBody { get; protected set; }

    public virtual string TabChars => "    ";

    public virtual string[] GenerateText(IComponentGenerationContext? generationContext)
    {
        var text = new List<string>();

        if (DocComment is not null)
        {
            var commentStrings = DocComment.GenerateText(generationContext);

            for (var i = 0; i < commentStrings.Length; i++)
            {
                commentStrings[i] = TabChars + commentStrings[i];
            }

            text.AddRange(commentStrings);
        }

        text.AddRange(GenerateTextConcrete(generationContext));

        return [.. text];
    }

    public void AddParameter(ParameterSimple parameter)
    {
        if (_params.ContainsKey(parameter.Name))
        {
            throw new ArgumentException($"Parameter with key \"{parameter.Name}\" already exists", nameof(parameter));
        }

        _params.Add(parameter.Name, parameter);
    }

    public void AddBodyString(string textLine) => _bodyStrings.Add(textLine ?? string.Empty);

    public void UpdateBodyString(int index, string newValue) =>
        _bodyStrings[GuardRule.Allow.Range(0, _bodyStrings.Count - 1, index, $"{nameof(index)} is out of range", nameof(index))] = newValue ?? string.Empty;

    public void AddBodyStrings(IEnumerable<string> textLines) => _bodyStrings.AddRange(textLines ?? Enumerable.Empty<string>());
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Field;

/// <summary>
/// C# class field
/// </summary>
public class CSClassField : ClassField, IPropertyOrField
{
    private static string? GetInitialValue(string? initialValue, bool isStatic, CSharpTypeBase type)
    {
        if (isStatic ||
            !string.IsNullOrEmpty(initialValue))
        {
            return initialValue;
        }

        if (type is CSharpReferenceType refType &&
            refType.SupportNullableRefTypes &&
            !refType.IsNullableByDomain)
        {
            return "default!";
        }

        return initialValue;
    }

    public CSClassField(
        CSharpTypeBase type,
        string name,
        CSClass? owningClass = null,
        XmlComment? docComment = null,
        ElementVisibilityAbstract? visibility = null,
        string? initialValue = null,
        bool isStatic = false,
        string? additionalKeywords = null
    ) : base(
        name,
        owningClass,
        docComment,
        visibility,
        GetInitialValue(initialValue, isStatic, GuardRule.Forbid.Null(type, nameof(type))),
        isStatic
    )
    {
        Type = type;
        AdditionalKeywords = additionalKeywords;
    }

    public CSharpTypeBase Type { get; private set; }

    public new XmlComment? DocComment { get => (XmlComment?)_docComment; set => _docComment = value; }

    public string? AdditionalKeywords { get; protected set; }

    protected override string GenerateTextConcrete(IComponentGenerationContext? generationContext)
    {
        var addKeywords = string.Empty;

        if (!string.IsNullOrEmpty(AdditionalKeywords))
        {
            addKeywords += AdditionalKeywords + " ";
        }

        if (_isStatic)
        {
            addKeywords += "static ";
        }

        var modernGen = generationContext is ModernComponentGenerationContext genContext;

        return string.Format(
            "{0}{1}{2}{3} {4}{5};",
            TabChars,
            (modernGen
                ? _visibility.ToString() + " "
                : _visibility.Value != ElementVisibilityEnum.Private ? _visibility.ToString() + " " : string.Empty
            ),
            addKeywords,
            Type,
            _name,
            string.IsNullOrEmpty(_initialValue) ? string.Empty : " = " + _initialValue
        );
    }

    public override string TabChars => CSharpHelper.C_TAB;
}

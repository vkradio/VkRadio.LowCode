using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;

public class CSConstructor : CSMethod
{
    public CSConstructor(
        CSClass cSharpClass,
        XmlComment? docComment = null,
        ElementVisibilityAbstract? visibility = null,
        string? baseText = null,
        IEnumerable<string>? bodyStrings = null,
        IEnumerable<ParameterSimple>? parameters = null,
        bool isStatic = false,
        bool hintSingleLine = false
    ) : base(
        cSharpClass,
        cSharpClass.Name,
        docComment,
        visibility ?? throw new ArgumentNullException($"{nameof(visibility)} should be set explicitly", nameof(visibility)),
        null,
        null,
        bodyStrings,
        parameters,
        isStatic,
        hintSingleLine
    )
    {
        BaseText = baseText;
    }

    protected override IEnumerable<string> GenerateMethodNameStrings(IComponentGenerationContext? generationContext)
    {
        var methodParams = GenerateMethodParamsStrings().ToList();

        var firstWords = new List<string>();

        var modernGen = generationContext is ModernComponentGenerationContext;

        if (!IsStatic && (modernGen || Visibility.Value != ElementVisibilityEnum.Private))
        {
            firstWords.Add(Visibility.ToString()!);
        }

        if (IsStatic)
        {
            firstWords.Add("static");
        }

        firstWords.Add(Name);

        var firstWordsLine = string.Join(" ", firstWords);

        var addKeywords = string.Empty;

        if (IsStatic)
        {
            addKeywords += "static ";
        }

        var methodNameStrings = new List<string>
        {
            string.Format(
                "{0}{1}(",
                CSharpHelper.C_TAB,
                firstWordsLine
            )
        };

        if (methodParams.Count <= 1)
        {
            methodNameStrings[0] += string.Format("{0}){1}", methodParams.FirstOrDefault(), string.IsNullOrEmpty(BaseText) ? string.Empty : (" " + BaseText));
        }
        else
        {
            methodNameStrings.AddRange(methodParams
                .Select((x, i) => $"{TabChars}{TabChars}{x}{((i == methodParams.Count - 1) ? string.Empty : ",")}")
            );
            methodNameStrings.Add($"{TabChars}){(string.IsNullOrEmpty(BaseText) ? string.Empty : (" " + BaseText))}");
        }

        return methodNameStrings;
    }

    protected override string[] GenerateTextConcrete(IComponentGenerationContext? generationContext)
    {
        var classBodyText = base.GenerateTextConcrete(generationContext);

        if (IsStatic && Class.Constants.Values.Any(x => !x.TrueConst))
        {
            if (HintSingleLineBody)
            {
                throw new InvalidOperationException("Unable to add initialization for static class fields to a single-line static constructor");
            }

            var lines = classBodyText
                .Take(classBodyText.Length - 1)
                .ToList();

            if (lines.Count != 2)
            {
                lines.Add(string.Empty);
            }

            lines.AddRange(Class
                .Constants
                .Values
                .Where(x => !x.TrueConst)
                .Select(x => $"{CSharpHelper.C_TAB}{CSharpHelper.C_TAB}{x.Name} = {x.Value};")
            );

            lines.Add($"{CSharpHelper.C_TAB}}}");

            return lines.ToArray();
        }
        else
        {
            return classBodyText;
        }
    }

    public string? BaseText { get; private set; }
}

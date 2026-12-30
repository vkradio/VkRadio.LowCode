using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using AbstClassNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Class;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;

/// <summary>
/// C# class method
/// </summary>
public class CSMethod : AbstClassNS.Method
{
    public CSMethod(
        CSClass owningClass,
        string name,
        XmlComment? docComment = null,
        ElementVisibilityAbstract? visibility = null,
        CSharpTypeBase? returnType = null,
        string? additionalKeywords = null,
        IEnumerable<string>? bodyStrings = null,
        IEnumerable<ParameterSimple>? parameters = null,
        bool isStatic = false,
        bool hintSingleLine = false
    ) : base(
        owningClass,
        name,
        docComment,
        visibility,
        bodyStrings,
        parameters,
        isStatic,
        hintSingleLine
    )
    {
        ReturnType = returnType.TypeOrDefault();
        AdditionalKeywords = additionalKeywords;
    }

    protected virtual IEnumerable<string> GenerateMethodParamsStrings()
    {
        var paramStrings = Params
            .Values
            .Cast<CSParameter>()
            .Select(x => x.ToString());

        if (Params.Count > 4)
        {
            return paramStrings;
        }
        else
        {
            return [string.Join(", ", paramStrings)];
        }
    }

    protected virtual IEnumerable<string> GenerateMethodNameStrings(IComponentGenerationContext? generationContext)
    {
        var methodParams = GenerateMethodParamsStrings().ToList();

        var addKeywords = string.Empty;

        if (IsStatic)
        {
            addKeywords += "static ";
        }

        if (AdditionalKeywords is not null)
        {
            addKeywords += AdditionalKeywords + " ";
        }

        var methodNameStrings = new List<string>
        {
            string.Format(
                "{0}{1}{2}{3} {4}(",
                TabChars,
                Visibility.Value != ElementVisibilityEnum.Private ? Visibility.ToString() + " " : string.Empty,
                addKeywords,
                ReturnType,
                Name
            )
        };

        if (methodParams.Count <= 1)
        {
            methodNameStrings[0] += string.Format("{0})", methodParams.FirstOrDefault());
        }
        else
        {
            methodNameStrings.AddRange(methodParams
                .Select((x, i) => $"{TabChars}{TabChars}{x}{((i == methodParams.Count - 1) ? string.Empty : ",")}")
            );
            methodNameStrings.Add($"{TabChars})");
        }

        return methodNameStrings;
    }

    public new CSClass Class { get => (CSClass)base.Class; protected set => base.Class = value; }

    public new XmlComment? DocComment { get => (XmlComment?)base.DocComment; protected set => base.DocComment = value; }

    public override string TabChars => CSharpHelper.C_TAB;

    protected override string[] GenerateTextConcrete(IComponentGenerationContext? generationContext)
    {
        var text = new List<string>();

        var methodNameStrings = GenerateMethodNameStrings(generationContext).ToList();
        
        if (!HintSingleLineBody || methodNameStrings.Count > 1)
        {
            text.AddRange(methodNameStrings);
            text.Add(TabChars + "{");

            foreach (var str in BodyStrings)
            {
                if (!string.IsNullOrEmpty(str))
                {
                    var bodyString = TabChars + TabChars + str;

                    if (HintSingleLineBody && !str.StartsWith("return"))
                    {
                        bodyString = $"{TabChars}{TabChars}return {str}";
                    }

                    text.Add(bodyString);
                }
                else
                {
                    text.Add(string.Empty);
                }
            }

            text.Add(TabChars + "}");
        }
        else
        {
            text.Add(methodNameStrings.First() + " => " + string.Join(" ", BodyStrings));
        }

        return [.. text];
    }

    public CSharpTypeBase ReturnType { get; private set; }

    public string? AdditionalKeywords { get; private set; }
}

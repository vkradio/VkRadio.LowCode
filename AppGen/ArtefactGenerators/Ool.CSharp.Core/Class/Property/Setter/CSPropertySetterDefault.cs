using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Setter;

public class CSPropertySetterDefault : ICSPropertyGetterOrSetter
{
    public CSPropertySetterDefault(ElementVisibilityClassic? visibility = null)
    {
        Visibility = visibility ?? ElementVisibilityClassic.Public;
    }

    public ElementVisibilityClassic Visibility { get; private set; }

    public bool SingleLine => true;

    public IEnumerable<string> GenerateText()
    {
        var text = "set;";

        if (Visibility != ElementVisibilityClassic.Public)
        {
            text = $"{Visibility} {text}";
        }

        return [text];
    }
}

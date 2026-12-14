namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Setter;

public class CSPropertySetterDefault : ICSPropertyGetterOrSetter
{
    public bool SingleLine => true;

    public IEnumerable<string> GenerateText() => ["set;"];
}

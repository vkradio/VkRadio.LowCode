namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Getter;

public class CSPropertyGetterDefault : ICSPropertyGetterOrSetter
{
    public bool SingleLine => true;

    public IEnumerable<string> GenerateText() => ["get;"];
}

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property;

public interface ICSPropertyGetterOrSetter
{
    bool SingleLine { get; }

    IEnumerable<string> GenerateText();
}

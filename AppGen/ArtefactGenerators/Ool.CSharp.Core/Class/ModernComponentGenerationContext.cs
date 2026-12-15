using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;

public class ModernComponentGenerationContext : IComponentGenerationContext
{
    public ModernComponentGenerationContext(bool fileScopedNamespace = true)
    {
        FileScopedNamespace = fileScopedNamespace;
    }

    public bool FileScopedNamespace { get; private set; }
}

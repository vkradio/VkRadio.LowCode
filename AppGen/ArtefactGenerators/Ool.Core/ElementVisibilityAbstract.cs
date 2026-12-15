using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;

public abstract class ElementVisibilityAbstract
{
    protected ElementVisibilityEnum _value;

    public ElementVisibilityEnum Value { get => _value; protected set => _value = value; }

    public abstract string ToString(IComponentGenerationContext? generationContext);
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class PrivateCtorForEfCore : CSConstructor
{
    public PrivateCtorForEfCore(CSClass owningClass, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComment)
        : base(
            owningClass,
            new Core.XmlComment(languageForComment == NaturalLanguageEnum.Ru
                ? "Закрытый конструктор (требуется для EF Core)"
                : "Private constructor (required for EF Core)"
            ),
            ElementVisibilityClassic.Private,
            null,
            null,
            null,
            false,
            false
        )
    {
    }
}

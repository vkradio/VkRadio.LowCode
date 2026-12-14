using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Constant;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property.Getter;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class ClassWithPredefinedValues : CSClassPredefinedDataObject
{
    private static NaturalLanguageEnum CommentsLanguage(EntityComponent component) => component.Package.ParentPackage.ParentPackage.Generator.PreferNaturalLanguageForComments;

    public ClassWithPredefinedValues(EntityComponent component, EntityDefinition entityDefinition)
        : base(
            "Predefined",
            GuardRule.Forbid.Null(component, nameof(component)),
            new XmlComment(CommentsLanguage(component) == NaturalLanguageEnum.Ru
                ? "Быстрое извлечение предопределенных объектов"
                : "Quick read of a predefined objects"
            )
        )
    {
        GuardRule.Forbid.Null(entityDefinition, nameof(entityDefinition));

        var commentsLanguage = CommentsLanguage(component);

        foreach (var pdo in entityDefinition.PredefinedEntityInstances)
        {
            var idConst = new CSClassConstant(
                new CSharpValueType(TypeEnum.Guid, false),
                false,
                NameHelper.NameToConstantId(pdo.Names),
                $"new Guid(\"{pdo.Id}\")",
                new XmlComment((commentsLanguage == NaturalLanguageEnum.Ru ? "id объекта " : "id of object ") + NameHelper.GetLocalNameUpperCase(pdo.Names, commentsLanguage)),
                ElementVisibilityClassic.Public
            );
            AddConstant(idConst);

            var predefProp = new CSProperty(
                NameHelper.AddBeginningNIfNeeded(NameHelper.NamesToPascalCase(pdo.Names)),
                null,
                null,
                ElementVisibilityClassic.Public,
                true,
                null,
                null,
                new XmlComment(NameHelper.GetLocalNameUpperCase(pdo.Names, commentsLanguage)),
                null,
                new CSharpReferenceDomainType(true, pdo.EntityDefinition.GetEntityClassName(), false)
            );
            var predefGetter = new CSPropertyGetterPredefinedObject(predefProp, pdo, NameHelper.NameToConstantId(pdo.Names));
            predefProp.SetGetter(predefGetter);
            AddProperty(predefProp);
        }
    }
}

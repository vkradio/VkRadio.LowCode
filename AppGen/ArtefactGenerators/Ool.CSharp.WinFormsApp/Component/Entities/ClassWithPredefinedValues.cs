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
    public ClassWithPredefinedValues(EntityComponent component, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComments)
        : base(
            "Predefined",
            GuardRule.Forbid.Null(component, nameof(component)),
            new XmlComment(languageForComments == NaturalLanguageEnum.Ru
                ? "Быстрое извлечение предопределенных объектов"
                : "Quick read of a predefined objects"
            )
        )
    {
        GuardRule.Forbid.Null(entityDefinition, nameof(entityDefinition));

        foreach (var predefinedDataObject in entityDefinition.PredefinedEntityInstances)
        {
            var idConst = new CSClassConstant(
                new CSharpValueType(TypeEnum.Guid, false),
                false,
                NameHelper.NameToConstantId(predefinedDataObject.Names),
                $"new Guid(\"{predefinedDataObject.Id}\")",
                new XmlComment((languageForComments == NaturalLanguageEnum.Ru ? "id объекта " : "id of object ") + NameHelper.GetLocalNameUpperCase(predefinedDataObject.Names, languageForComments)),
                ElementVisibilityClassic.Public
            );
            AddConstant(idConst);

            var predefProp = new CSProperty(
                NameHelper.AddBeginningNIfNeeded(NameHelper.NamesToPascalCase(predefinedDataObject.Names)),
                null,
                null,
                ElementVisibilityClassic.Public,
                true,
                null,
                null,
                new XmlComment(NameHelper.GetLocalNameUpperCase(predefinedDataObject.Names, languageForComments)),
                null,
                new CSharpReferenceDomainType(true, predefinedDataObject.EntityDefinition.GetEntityName(), false)
            );
            var predefGetter = new CSPropertyGetterPredefinedObject(predefProp, predefinedDataObject, NameHelper.NameToConstantId(predefinedDataObject.Names));
            predefProp.SetGetter(predefGetter);
            AddProperty(predefProp);
        }
    }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class EntityClass : CSClass
{
    public EntityClass(EntityComponent component, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComments)
        : base(
            entityDefinition.GetEntityName(),
            component,
            new XmlComment(entityDefinition.GetEntityNameInNaturalLang(languageForComments, true)),
            "BaseEntity, IAggregateRoot",
            true
        )
    {
        #region Class with Predefined values
        // 1. If Entity has predefined values: predefined class
        if (entityDefinition.PredefinedEntityInstances.Count != 0)
        {
            EmbeddedClassPredefined = new ClassWithPredefinedValues(component, entityDefinition, languageForComments);

            AddRegionWithClassParts(PredefinedEmptyRegionName, [EmbeddedClassPredefined]);
        }
        #endregion

        #region Region: Internals
        // 2. Region - Internals
        var internalsRegionName = languageForComments == NaturalLanguageEnum.Ru
            ? "Внутренняя реализация"
            : "Internals";

        // 2.1. If Entity has tables: readonly fields for collections
        var tableProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is IPFTTable)
            .ToList();

        var tablePropFields = tableProps
            .Select(x => new TablePropertyField(x, languageForComments))
            .ToList();

        tablePropFields.ForEach(AddField);

        // 2.2. If Entity has tables: collections "to delete", corresponding to collections above
        var tablePropToDeleteFields = tablePropFields
            .Select(x => new TablePropertyToDeleteField(x))
            .ToList();

        tablePropToDeleteFields.ForEach(AddField);

        // 2.3. Private constructor for EF Core
        var privateEfCoreCtor = new PrivateCtorForEfCore(this, entityDefinition, languageForComments);
        AddConstructor(CSharpHelper.GenerateMethodKey(privateEfCoreCtor), privateEfCoreCtor);

        var objectsForRegion = tablePropFields
            .Cast<object>()
            .Concat(tablePropToDeleteFields)
            .Concat([privateEfCoreCtor])
            .ToList();

        AddRegionWithClassParts(internalsRegionName, objectsForRegion);
        #endregion

        #region Region: FKs
        // 3. If Entity has references or is a part of a table owner: Region - FKs
        var referenceProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is PFTDependentLink)
            .ToList();

        var fkProperties = referenceProps
            .Select(x => new FKProperty(x, languageForComments))
            .ToList();

        if (fkProperties.Count != 0)
        {
            fkProperties.ForEach(AddProperty);

            var regionName = languageForComments == NaturalLanguageEnum.Ru
                ? "Внешние ключи"
                : "FKs";
            AddRegionWithClassParts(regionName, fkProperties.Cast<object>().ToList());
        }
        #endregion

        #region Public Entity Properties
        // 4. Normal public properties, together with IReadOnlyCollection<> properties linked to private fields for table-part properties
        var normapProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Select(x => new NormalPublicProperty(x, tablePropFields, languageForComments))
            .ToList();

        normapProps.ForEach(AddProperty);

        AddRegionWithClassParts(null, normapProps.Cast<object>().ToList());
        #endregion

        #region Create and update
        // 5. Constructor to create a new object
        var publicCtor = new PublicCtor(this, entityDefinition, languageForComments);
        AddConstructor(publicCtor);

        // 6. Updater to edit the existing object
        var updateMethod = new UpdateMethod(this, entityDefinition, languageForComments);
        AddMethod(updateMethod);
        #endregion

        #region Collection items edit method
        // 7. If Entity has tables, for each - pair of methods: AddItem, RemoveItem
        var tablePropEditMethods = tableProps
            .Select<PropertyDefinition, IEnumerable<CSMethod>>(x => [
                new TablePropAddItemMethod(this, x, languageForComments),
                new TablePropDeleteItemMethod(this, x, languageForComments)
            ])
            .SelectMany(x => x)
            .ToList();

        tablePropEditMethods.ForEach(AddMethod);
        #endregion

        IEnumerable<CSMethod> mainMethods = [publicCtor, updateMethod];
        var mainMethodsRegion = mainMethods
            .Concat(tablePropEditMethods)
            .Cast<object>()
            .ToList();
        AddRegionWithClassParts(null, mainMethodsRegion);

        #region Region: Collection database managemement methods
        // 8. If Entity has tables: Region - Delete related database rows: Move{PropName}ToDeletion methods
        var deleteFromDbMethods = tableProps
            .Select(x => new DeleteFromDbMethod(this, x))
            .ToList();

        if (deleteFromDbMethods.Count != 0)
        {
            deleteFromDbMethods.ForEach(AddMethod);

            var regionName = languageForComments == NaturalLanguageEnum.Ru
                ? "Удаление зависимых записей БД"
                : "Deletion of child database records";
            AddRegionWithClassParts(regionName, deleteFromDbMethods.Cast<object>().ToList());
        }
        #endregion
    }
}

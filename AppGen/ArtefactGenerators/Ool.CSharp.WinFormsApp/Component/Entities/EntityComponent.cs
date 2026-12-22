using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class EntityComponent : CSComponentWMainClass
{
    public EntityComponent(EntitiesPackage package, EntityDefinition entityDefinition)
        : base(package, $"{entityDefinition.GetEntityClassName()}.cs")
    {
        var preferNaturalLanguageForComments = package.ParentPackage.ParentPackage.Generator.PreferNaturalLanguageForComments;

        var entityClass = new CSClass(
            entityDefinition.GetEntityClassName(),
            this,
            new XmlComment(NameHelper.GetLocalNameUpperCase(entityDefinition.Names, preferNaturalLanguageForComments)),
            "BaseEntity, IAggregateRoot",
            true
        );
        AddClass(entityClass);

        #region Class with Predefined values
        // 1. If Entity has predefined values: predefined class
        if (entityDefinition.PredefinedEntityInstances.Count != 0)
        {
            entityClass.EmbeddedClassPredefined = new ClassWithPredefinedValues(this, entityDefinition);

            entityClass.AddRegionWithClassParts(entityClass.PredefinedEmptyRegionName, [entityClass.EmbeddedClassPredefined]);
        }
        #endregion

        #region Region: Internals
        // 2. Region - Internals
        var internalsRegionName = preferNaturalLanguageForComments == NaturalLanguageEnum.Ru
            ? "Внутренняя реализация"
            : "Internals";

        var internalsRegionClassParts = new List<object>();

        // 2.1. If Entity has tables: readonly fields for collections
        var tableProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is IPFTTable)
            .ToList();

        var tablePropFields = tableProps
            .Select(x => new TablePropertyField(x, preferNaturalLanguageForComments))
            .ToList();

        tablePropFields.ForEach(x => entityClass.AddField(x));

        // 2.2. If Entity has tables: collections "to delete", corresponding to collections above
        var tablePropToDeleteFields = tablePropFields
            .Select(x => new TablePropertyToDeleteField(x))
            .ToList();

        tablePropToDeleteFields.ForEach(x => entityClass.AddField(x));

        // 2.3. Private constructor for EF Core
        var privateEfCoreCtor = new PrivateCtorForEfCore(entityClass, entityDefinition, preferNaturalLanguageForComments);
        entityClass.AddConstructor(privateEfCoreCtor);

        var objectsForRegion = tablePropFields
            .Cast<object>()
            .Concat(tablePropToDeleteFields)
            .Concat([privateEfCoreCtor])
            .ToList();

        entityClass.AddRegionWithClassParts(internalsRegionName, objectsForRegion);
        #endregion

        #region Region: FKs
        // 3. If Entity has references or is a part of a table owner: Region - FKs
        var referenceProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is PFTDependentLink)
            .ToList();

        var fkProperties = referenceProps
            .Select(x => new FKProperty(x, preferNaturalLanguageForComments))
            .ToList();

        if (fkProperties.Count != 0)
        {
            fkProperties.ForEach(x => entityClass.AddProperty(x));

            var regionName = preferNaturalLanguageForComments == NaturalLanguageEnum.Ru
                ? "Внешние ключи"
                : "FKs";
            entityClass.AddRegionWithClassParts(regionName, fkProperties.Cast<object>().ToList());
        }
        #endregion

        #region Public Entity Properties
        // 4. Normal public properties, together with IReadOnlyCollection<> properties linked to private fields for table-part properties
        var normapProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Select(x => new NormalPublicProperty(x, tablePropFields, preferNaturalLanguageForComments))
            .ToList();

        normapProps.ForEach(x => entityClass.AddProperty(x));

        entityClass.AddRegionWithClassParts(null, normapProps.Cast<object>().ToList());
        #endregion

        #region Create and update
        // 5. Constructor to create a new object
        var publicCtor = new PublicCtor(entityClass, entityDefinition, preferNaturalLanguageForComments);
        entityClass.AddConstructor(publicCtor);

        // 6. Updater to edit the existing object
        var updateMethod = new UpdateMethod(entityClass, entityDefinition, preferNaturalLanguageForComments);
        entityClass.AddMethod(updateMethod);
        #endregion

        #region Collection items edit method
        // 7. If Entity has tables, for each - pair of methods: AddItem, RemoveItem
        //var tablePropEditMethods = tableProps
        //    .Select()
        #endregion

        #region Region: Collection database managemement methods
        // 8. If Entity has tables: Region - Delete related database rows: Move{PropName}ToDeletion methods
        #endregion
    }

    public new EntitiesPackage Package => (EntitiesPackage)(base.Package ?? throw new InvalidOperationException($"{nameof(base.Package)} not set"));
}

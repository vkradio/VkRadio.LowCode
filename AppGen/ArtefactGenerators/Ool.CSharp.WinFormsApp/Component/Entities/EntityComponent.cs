using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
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

        // 1. If Entity has predefined values: predefined class
        if (entityDefinition.PredefinedEntityInstances.Count != 0)
        {
            entityClass.EmbeddedClassPredefined = new ClassWithPredefinedValues(this, entityDefinition);

            entityClass.AddRegionWithClassParts(entityClass.PredefinedEmptyRegionName, [entityClass.EmbeddedClassPredefined]);
        }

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

        if (tableProps.Count != 0)
        {

        }

        // 2.2. If Entity has tables: collections "to delete", corresponding to collections above

        // 2.3. Private constructor for EF Core

        // 3. If Entity has references or is a part of a table owner: Region - FKs

        // 4. Normal public properties, together with IReadOnlyCollection<> properties linked to private fields for table-part properties

        // 5. Constructor to create a new object

        // 6. Updater to edit the existing object

        // 7. If Entity has tables, for each - pair of methods:

        // 7.1. Add item

        // 7.2. Remove item

        // 8. If Entity has tables: Region - Delete related database rows: Move{PropName}ToDeletion methods



        //var msSqlTarget = package.ParentPackage.ParentPackage.Generator.MsSqlTarget;

        //if (msSqlTarget is not null)
        //{
        //    var dbSchema = ((ArtefactGeneratorSql)msSqlTarget.ArtefactGenerator).DBSchemaMetaModel;

        //    var entitySqlCorrespondence = dbSchema.TableAndSourceCorrespondences[entityDefinition.Id];
        //}
    }

    public new EntitiesPackage Package => (EntitiesPackage)(base.Package ?? throw new InvalidOperationException($"{nameof(base.Package)} not set"));
}

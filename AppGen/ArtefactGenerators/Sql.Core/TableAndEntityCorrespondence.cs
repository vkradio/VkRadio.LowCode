using VkRadio.LowCode.AppGen.Domain;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

/// <summary>
/// Correspondence between a table and an Entity type definition
/// </summary>
public class TableAndEntityCorrespondence : TableAndSourceCorrespondence
{
    private readonly List<PropertyCorrespondence> _propertyCorrespondences = [];

    public TableAndEntityCorrespondence(Table table, DBSchemaDomainModel dbSchemaDomainModel, EntityDefinition entityDefinition)
        : base(table, dbSchemaDomainModel)
    {
        EntityDefinition = GuardRule.Forbid.Null(entityDefinition, nameof(entityDefinition));
    }

    /// <summary>
    /// Entity definition
    /// </summary>
    public EntityDefinition EntityDefinition { get; private set; }

    /// <summary>
    /// Correspondence of table fields to Entity properties
    /// </summary>
    public IReadOnlyList<PropertyCorrespondence> PropertyCorrespondences => _propertyCorrespondences.AsReadOnly();

    public void AddPropertyCorrespondence(PropertyCorrespondence propertyCorrespondence)
    {
        GuardRule.Forbid.Expression(
            pk => _propertyCorrespondences.Any(x => x.PropertyDefinition.Id == pk.PropertyDefinition.Id),
            propertyCorrespondence,
            $"{nameof(propertyCorrespondence)} has duplicate PropertyDefinition Id: {propertyCorrespondence.PropertyDefinition.Id}",
            nameof(propertyCorrespondence)
        );

        _propertyCorrespondences.Add(propertyCorrespondence);
    }
}

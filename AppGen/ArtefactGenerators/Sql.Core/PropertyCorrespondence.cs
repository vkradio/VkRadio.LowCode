using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

/// <summary>
/// Mutual correspondence of table field and entity type property
/// </summary>
public class PropertyCorrespondence
{
    public PropertyCorrespondence(ITableField tableField, TableAndEntityCorrespondence tableAndEntityCorrespondence, PropertyDefinition propertyDefinition)
    {
        TableField = GuardRule.Forbid.Null(tableField, nameof(tableField));
        TableAndEntityCorrespondence = GuardRule.Forbid.Null(tableAndEntityCorrespondence, nameof(tableAndEntityCorrespondence));
        PropertyDefinition = GuardRule.Forbid.Null(propertyDefinition, nameof(propertyDefinition));
    }

    /// <summary>
    /// Table field
    /// </summary>
    public ITableField TableField { get; private set; }

    /// <summary>
    /// Mutual correspondence of Entity definition and a table
    /// </summary>
    public TableAndEntityCorrespondence TableAndEntityCorrespondence { get; private set; }

    /// <summary>
    /// Property definition in Entity
    /// </summary>
    public PropertyDefinition PropertyDefinition { get; private set; }
}

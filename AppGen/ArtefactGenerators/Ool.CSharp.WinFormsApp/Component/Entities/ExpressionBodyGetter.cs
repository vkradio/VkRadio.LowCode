using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Property;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class ExpressionBodyGetter : ICSPropertyGetterOrSetter
{
    private readonly string _fieldName;

    public ExpressionBodyGetter(IPropertyDefinition propertyDefinition, IEnumerable<TablePropertyField> tablePropertyFields)
    {
        GuardRule.Forbid.Null(propertyDefinition, nameof(propertyDefinition));
        GuardRule.Forbid.NullOrEmpty(tablePropertyFields, nameof(tablePropertyFields));

        var field = tablePropertyFields.FirstOrDefault(x => x.PropertyDefinition.Id == propertyDefinition.Id)
            ?? throw new ArgumentException($"{nameof(propertyDefinition)} not found in {tablePropertyFields}", nameof(tablePropertyFields));

        _fieldName = field.Name;
    }

    public bool SingleLine => true;

    public IEnumerable<string> GenerateText() => [$" => {_fieldName}.AsReadOnly();"];
}

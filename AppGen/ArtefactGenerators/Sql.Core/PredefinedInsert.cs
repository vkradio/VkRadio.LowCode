using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

public abstract class PredefinedInsert : ITextDefinition
{
    protected const string c_insertPattern = "insert into {0}{1}{2} ({3}) values ({4});";

    protected readonly List<FieldValue> _fieldValues = [];

    protected PredefinedInsert(Table table, SchemaDeploymentScript schemaDeploymentScript)
    {
        Table = GuardRule.Forbid.Null(table, nameof(table));
        SchemaDeploymentScript = GuardRule.Forbid.Null(schemaDeploymentScript, nameof(schemaDeploymentScript));
    }

    public SchemaDeploymentScript SchemaDeploymentScript { get; protected set; }

    public IReadOnlyList<FieldValue> FieldValues => _fieldValues.AsReadOnly();

    public Table Table { get; protected set; }

    public abstract string ObjectNameOpeningQuoteSymbol { get; }

    public abstract string ObjectNameClosingQuoteSymbol { get; }

    public void AddFieldValue(FieldValue fieldValue)
    {
        GuardRule.Forbid.Null(fieldValue, nameof(fieldValue));
        GuardRule.Forbid.Expression(fv => _fieldValues.Any(x => x.Field.Name.Equals(fv.Field.Name)), fieldValue, $"{nameof(fieldValue)} contains duplicated field: {fieldValue.Field.Name}", nameof(fieldValue));

        _fieldValues.Add(fieldValue);
    }

    public string[] GenerateText()
    {
        var fieldsText = string.Empty;

        foreach (var fv in _fieldValues)
        {
            if (fieldsText != string.Empty)
            {
                fieldsText += ", ";
            }

            fieldsText += ObjectNameOpeningQuoteSymbol + fv.Field.Name + ObjectNameClosingQuoteSymbol;
        }

        var valuesText = string.Empty;

        foreach (var fv in _fieldValues)
        {
            if (valuesText != string.Empty)
            {
                valuesText += ", ";
            }

            valuesText += fv.Value;
        }

        return
        [
            string.Format(
                c_insertPattern,
                ObjectNameOpeningQuoteSymbol, Table.Name, ObjectNameClosingQuoteSymbol,
                fieldsText,
                valuesText
            )
        ];
    }
}

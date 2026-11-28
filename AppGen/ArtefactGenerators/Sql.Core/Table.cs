using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

public abstract class Table : ITextDefinition
{
    protected readonly List<ForeignKeyField> _foreignKeyFields = [];
    protected readonly List<ValueField> _valueFields = [];

    /// <summary>
    /// Public constructor to set a table name
    /// </summary>
    /// <param name="name">Table name</param>
    /// <param name="schemaDeploymentScript">Logical representation of an SQL database deployment script</param>
    protected Table(string name, SchemaDeploymentScript schemaDeploymentScript)
    {
        Name = GuardRule.Forbid.NullOrEmpty(name, nameof(name));
        SchemaDeploymentScript = GuardRule.Forbid.Null(schemaDeploymentScript, nameof(schemaDeploymentScript));
        PrimaryKey = default!;
    }

    /// <summary>
    /// Generate a table declaration &quot;tail&quot; - that located between a closing bracket and a semicolon (;)
    /// </summary>
    /// <returns></returns>
    protected virtual string GenerateTableDefTail() => string.Empty;

    public string Name { get; protected set; }

    public SchemaDeploymentScript SchemaDeploymentScript { get; protected set; }

    public IReadOnlyList<ForeignKeyField> ForeignKeyFields => _foreignKeyFields.AsReadOnly();

    public IReadOnlyList<ITableField> AllFields
    {
        get
        {
            var fields = new List<ITableField>();

            // Add a Primary Key
            if (PrimaryKey is PKSingle pkSingle)
            {
                fields.Add(pkSingle);
            }
            //else if (_primaryKey is PKCompound pkCompound)
            //{
            //    foreach (PKCompoundPart keyPart in pkCompound.Parts)
            //        fields.Add(keyPart);
            //}
            else
            {
                throw new ApplicationException(string.Format("Unsupported PrimaryKey type: {0}.", PrimaryKey.GetType().Name));
            }

            // Add fields for explicit (non-reference) values
            fields.AddRange(_valueFields);

            // Add fields for ordinary FKs
            fields.AddRange(_foreignKeyFields);

            //// Add fields for dynamically typed compound FKs
            //foreach (DynamicTypeForeignKey dynFK in _dynamicTypeForeignKeys)
            //{
            //    fields.Add(dynFK.RefField);
            //    fields.Add(dynFK.TypeField);
            //}

            return fields.AsReadOnly();
        }
    }

    public IReadOnlyList<ValueField> ValueFields => _valueFields.AsReadOnly();

    public PrimaryKey PrimaryKey { get; protected set; }

    public abstract string ObjectNameOpeningQuoteSymbol { get; }

    public abstract string ObjectNameClosingQuoteSymbol { get; }

    public void AddValueField(ValueField valueField)
    {
        GuardRule.Forbid.Null(valueField, nameof(valueField));
        GuardRule.Forbid.Expression((ValueField vf) => _valueFields.Any(x => x.Name.Equals(vf.Name, StringComparison.InvariantCultureIgnoreCase)), valueField, $"{nameof(valueField)} has not unique name: {valueField.Name}", nameof(valueField));

        _valueFields.Add(valueField);
    }

    public void AddForeignKeyField(ForeignKeyField fkField)
    {
        GuardRule.Forbid.Null(fkField, nameof(fkField));
        GuardRule.Forbid.Expression((ForeignKeyField fk) => _foreignKeyFields.Any(x => x.Name.Equals(fk.Name, StringComparison.InvariantCultureIgnoreCase)), fkField, $"{nameof(fkField)} has not unique name: {fkField.Name}", nameof(fkField));

        _foreignKeyFields.Add(fkField);
    }

    public string[] GenerateText()
    {
        var result = new List<string>
        {
            string.Format("create table {0}{1}{2}", ObjectNameOpeningQuoteSymbol, Name, ObjectNameClosingQuoteSymbol),
            "("
        };

        var fields = AllFields;

        for (var i = 0; i < fields.Count; i++)
        {
            var fieldStrings = fields[i].GenerateText();

            if (fieldStrings.Length != 0)
            {
                for (var j = 0; j < fieldStrings.Length; j++)
                {
                    fieldStrings[j] = DBSchemaHelper.C_TAB + fieldStrings[j];
                }

                if (i < fields.Count - 1)
                {
                    fieldStrings[^1] += ",";
                }

                result.AddRange(fieldStrings);
            }
        }

        result.Add(")" + GenerateTableDefTail() + ";");

        return [.. result];
    }
}

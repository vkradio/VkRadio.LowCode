using System.Globalization;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

/// <summary>
/// Table field that stores an explicit value (not a foreign key or something alike)
/// </summary>
public abstract class ValueField : ITableField
{
    protected readonly List<string> _sqlTypesWDeniedDefaults = [];
    
    protected readonly bool _generateConstraintsInline = true;

    protected abstract void SetupStringField(PropertyDefinition propertyDefinition);

    protected virtual void SetupStringFieldDefault(bool defaultDeniedBySql, PropertyDefinition propertyDefinition)
    {
        if (!defaultDeniedBySql && propertyDefinition.DefaultValue is not null)
        {
            // TODO: Use the simplest SQL Escape. Indeally we need to implement a fully secure escape mechanism according to all rules
            DefaultValue = EntityPropertyCorrespondence!.TableAndEntityCorrespondence.DBSchemaDomainModel.GetValueStringForString((string)propertyDefinition.DefaultValue);
            //DefaultValue = "N'" + ((string)in_propertyDefinition.DefaultValue).Replace("'", "''") + "'";
        }
    }
    protected abstract void SetupUniqueCodeField(PropertyDefinition propertyDefinition);

    /// <summary>
    /// Field name (without qout symbols)
    /// </summary>
    public string Name { get; protected set; }

    /// <summary>
    /// Are NULL values allowed
    /// </summary>
    public bool Nullable { get; protected set; }

    /// <summary>
    /// SQL type (string literal)
    /// </summary>
    public string SqlType { get; protected set; } = default!;

    public abstract string BoolSqlType { get; }

    public virtual string DateTimeSqlType { get; } = "datetime";

    public abstract string ObjectNameOpeningQuoteSymbol { get; }

    public abstract string ObjectNameClosingQuoteSymbol { get; }

    /// <summary>
    /// Table that owns this field
    /// </summary>
    public Table Table { get; protected set; }

    /// <summary>
    /// Data object type property definition, that corresponds to this field
    /// </summary>
    public PropertyCorrespondence? EntityPropertyCorrespondence { get; protected set; }

    /// <summary>
    /// Default value (string literal, or null, if there is no default value)
    /// </summary>
    public string? DefaultValue { get; protected set; }

    /// <summary>
    /// Is value unique throughout a table
    /// </summary>
    public bool Unique { get; protected set; }

    /// <summary>
    /// Table field constructor with an explicit value, based on a property definition
    /// </summary>
    /// <param name="tableAndEntityCorrespondence"></param>
    /// <param name="propertyDefinition"></param>
    /// <param name="generateConstraintsInline"></param>
    protected ValueField(TableAndEntityCorrespondence tableAndEntityCorrespondence, PropertyDefinition propertyDefinition, bool generateConstraintsInline)
    {
        GuardRule.Forbid.Null(tableAndEntityCorrespondence, nameof(tableAndEntityCorrespondence));
        GuardRule.Forbid.Null(propertyDefinition, nameof(propertyDefinition));

        Table = tableAndEntityCorrespondence.Table;
        Name = NameHelper.NameToUnderscoreSeparatedName(propertyDefinition.Names[NaturalLanguageEnum.En]);
        Nullable = propertyDefinition.FunctionalType.Nullable;
        Unique = propertyDefinition.FunctionalType.Unique;
        EntityPropertyCorrespondence = new PropertyCorrespondence(this, tableAndEntityCorrespondence, propertyDefinition);
        _generateConstraintsInline = generateConstraintsInline;

        var propDef = EntityPropertyCorrespondence.PropertyDefinition;

        // Set the SQL type and default value.
        // TODO: Make SQL types as close to SQL standard as possible
        if (propDef.FunctionalType is PFTBoolean)
        {
            SqlType = BoolSqlType;

            if (EntityPropertyCorrespondence.PropertyDefinition.DefaultValue is not null)
            {
                DefaultValue = (bool)EntityPropertyCorrespondence.PropertyDefinition.DefaultValue
                    ? "1"
                    : "0";
            }
        }
        else if (propDef.FunctionalType is PFTDateTime)
        {
            SqlType = DateTimeSqlType;
        }
        else if (propDef.FunctionalType is PFTDecimal)
        {
            SqlType = "decimal(10, 2)";

            if (EntityPropertyCorrespondence.PropertyDefinition.DefaultValue is not null)
            {
                DefaultValue = ((decimal)EntityPropertyCorrespondence.PropertyDefinition.DefaultValue).ToString(CultureInfo.InvariantCulture);
            }
        }
        else if (propDef.FunctionalType is PFTInteger)
        {
            SqlType = "integer";

            if (EntityPropertyCorrespondence.PropertyDefinition.DefaultValue is not null)
            {
                DefaultValue = ((int)EntityPropertyCorrespondence.PropertyDefinition.DefaultValue).ToString();
            }
        }
        else if (propDef.FunctionalType is PFTUniqueCode)
        {
            SetupUniqueCodeField(propDef);
        }
        else if (propDef.FunctionalType is PFTString)
        {
            SetupStringField(propDef);
        }
        else
        {
            throw new ApplicationException(string.Format("Unsupported PropertyFunctionalType for ValueField: {0}.", propDef.FunctionalType.GetType().Name));
        }
    }

    /// <summary>
    /// Generate text representation of a declaration of SQL table field
    /// </summary>
    /// <returns>SQL declaration of a table field</returns>
    public virtual string[] GenerateText()
    {
        var result = string.Format("{0}{1}{2} {3} {4}", ObjectNameOpeningQuoteSymbol, Name, ObjectNameClosingQuoteSymbol, SqlType, Nullable ? "null" : "not null");

        if (_generateConstraintsInline)
        {
            if (Unique)
            {
                result += " " + DBSchemaHelper.C_KEYWORD_UNIQUE;
            }

            if (DefaultValue is not null)
            {
                result += string.Format(" {0} {1}", DBSchemaHelper.C_KEYWORD_DEFAULT, DefaultValue);
            }
        }

        return [result];
    }
}

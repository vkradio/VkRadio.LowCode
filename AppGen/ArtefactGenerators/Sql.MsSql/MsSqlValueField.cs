using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.MsSql;

public class MsSqlValueField : ValueField, IMsSqlConstraint
{
    public override string BoolSqlType => "bit";

    public override string ObjectNameOpeningQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string ObjectNameClosingQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public MsSqlValueField(TableAndEntityCorrespondence tableAndEntityCorrespondence, PropertyDefinition propertyDefinition)
        : base(tableAndEntityCorrespondence, propertyDefinition, false)
    {
    }

    protected override void SetupStringField(PropertyDefinition propertyDefinition)
    {
        var pft = (PFTString)propertyDefinition.FunctionalType;
        var len = pft.MaxLength;
        // TODO: Need to clarify whether it should be 4000 or 8000, because here
        // http://stackoverflow.com/questions/564755/sql-server-text-type-vs-varchar-data-type
        // is stated 8000, but it was used in text, and ntext probably will be twice less
        SqlType = string.Format("nvarchar({0})", len <= 4000 ? len.ToString() : "MAX");

        var defaultDeniedBySql = _sqlTypesWDeniedDefaults.Any(x => x == SqlType);

        SetupStringFieldDefault(defaultDeniedBySql, propertyDefinition);
    }

    protected override void SetupUniqueCodeField(PropertyDefinition propertyDefinition)
    {
        SqlType = MsSqlForeignKeyField.C_SQL_TYPE;
        // TODO: No default here, like it is not required
    }

    public IList<string> GenerateConstraints()
    {
        var result = new List<string>();

        if (Unique)
        {
            result.Add(string.Format("alter table {0}{1}{3} add constraint {0}ux_{1}_{2}{3} unique nonclustered ({0}{2}{0});", ObjectNameOpeningQuoteSymbol, Table.Name, Name, ObjectNameClosingQuoteSymbol));
        }

        if (DefaultValue is not null)
        {
            result.Add(string.Format("alter table {0}{1}{4} add constraint {0}df_{1}_{2}{4} default {3} for {0}{2}{0};", ObjectNameOpeningQuoteSymbol, Table.Name, Name, DefaultValue, ObjectNameClosingQuoteSymbol));
        }

        return result;
    }
}

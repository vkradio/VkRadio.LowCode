using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.SystemFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.MsSql;

class MsSqlForeignKeyField : ForeignKeyField, IMsSqlConstraint
{
    protected override string CreateDefaultValue(SRefObject srefObject)
    {
        return DBSchemaHelper.GuidToMsSqlValueString(srefObject.Key);
    }

    public MsSqlForeignKeyField(TableAndEntityCorrespondence tableAndEntityCorrespondence, PropertyDefinition propertyDefinition)
        : base(tableAndEntityCorrespondence, propertyDefinition)
    {
    }

    public const string C_SQL_TYPE = "uniqueidentifier";

    public override string ObjectNameOpeningQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string ObjectNameClosingQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string SqlType => C_SQL_TYPE;

    public IList<string> GenerateConstraints()
    {
        var result = new List<string>();

        if (Unique)
        {
            result.Add($"alter table {ObjectNameOpeningQuoteSymbol}{Table.Name}{ObjectNameOpeningQuoteSymbol} add constraint {ObjectNameOpeningQuoteSymbol}ux_{Table.Name}_{Name}{ObjectNameOpeningQuoteSymbol} unique nonclustered ({ObjectNameOpeningQuoteSymbol}{Name}{ObjectNameOpeningQuoteSymbol});");
        }

        if (DefaultValue is not null)
        {
            result.Add($"alter table {ObjectNameOpeningQuoteSymbol}{Table.Name}{ObjectNameOpeningQuoteSymbol} add constraint {ObjectNameOpeningQuoteSymbol}df_{Table.Name}_{Name}{ObjectNameOpeningQuoteSymbol} default {DefaultValue} for {ObjectNameOpeningQuoteSymbol}{Name}{ObjectNameOpeningQuoteSymbol};");
        }

        return result;
    }
}

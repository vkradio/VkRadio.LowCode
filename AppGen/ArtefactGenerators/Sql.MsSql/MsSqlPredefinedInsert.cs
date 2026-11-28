using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.MsSql;

public class MsSqlPredefinedInsert : PredefinedInsert
{
    public override string ObjectNameOpeningQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string ObjectNameClosingQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public MsSqlPredefinedInsert(Table table, SchemaDeploymentScript schemaDeploymentScript)
        : base(table, schemaDeploymentScript)
    {
    }
}

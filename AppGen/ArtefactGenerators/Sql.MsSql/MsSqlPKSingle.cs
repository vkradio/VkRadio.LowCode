using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.MsSql;

public class MsSqlPKSingle : PKSingle, IMsSqlConstraint
{
    public MsSqlPKSingle(MsSqlTable table)
        : base(table)
    {
    }

    public override string SqlType => "uniqueidentifier";

    public override string ObjectNameOpeningQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string ObjectNameClosingQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string[] GenerateText()
    {
        var result = base.GenerateText();
        result[0] = result[0].Replace(" primary key", string.Empty);
        return result;
    }

    public IList<string> GenerateConstraints()
    {
        var result = new List<string>
        {
            string.Format("alter table {0}{1}{3} add constraint {0}pk_{1}{3} primary key clustered ({0}{2}{3});", ObjectNameOpeningQuoteSymbol, Table.Name, Name, ObjectNameClosingQuoteSymbol)
        };

        return result;
    }
}

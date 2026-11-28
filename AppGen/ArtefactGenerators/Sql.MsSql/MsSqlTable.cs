using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.MsSql;

public class MsSqlTable : Table
{
    public MsSqlTable(string name, SchemaDeploymentScript schemaDeploymentScript)
        : base(name, schemaDeploymentScript)
    {
        PrimaryKey = new MsSqlPKSingle(this);
    }

    public override string ObjectNameOpeningQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string ObjectNameClosingQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public IList<string> GenerateConstraints()
    {
        var result = new List<string>();

        foreach (var field in AllFields)
        {
            var constraintField = (IMsSqlConstraint)field;
            result.AddRange(constraintField.GenerateConstraints());
        }

        if (result.Count != 0)
        {
            result.Add("go");
        }

        return result;
    }
}

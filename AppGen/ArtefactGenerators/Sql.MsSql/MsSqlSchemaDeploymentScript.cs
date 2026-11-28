using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.MsSql;

public class MsSqlSchemaDeploymentScript : SchemaDeploymentScript
{
    public MsSqlSchemaDeploymentScript(DBSchemaDomainModel dbSchemaDomainModel)
        : base(dbSchemaDomainModel)
    {
    }

    public override string ObjectNameOpeningQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string ObjectNameClosingQuoteSymbol => MsSqlCommons.ObjectNameQuoteSymbol;

    public override string[] Generate()
    {
        var target = DbSchemaDomainModel.ArtefactGeneratorSql.Target;
        var project = target.Project;
        var generator = DbSchemaDomainModel.ArtefactGeneratorSql;

        var result = new List<string>();

        var dbName = generator.DevelopmentDbParams.HasValue && !string.IsNullOrEmpty(generator.DevelopmentDbParams.Value.DbName)
            ? generator.DevelopmentDbParams.Value.DbName
            : "INSERT_ACTUAL_DB_NAME_HERE";

        result.Add($"create database {ObjectNameOpeningQuoteSymbol}{dbName}{ObjectNameClosingQuoteSymbol};");
        result.Add("go");
        result.Add($"use {ObjectNameOpeningQuoteSymbol}{dbName}{ObjectNameClosingQuoteSymbol};");
        result.Add("go");
        result.Add(string.Empty);

        foreach (var table in TablesSorted)
        {
            result.AddRange(table.GenerateText());
            result.Add("go");
            result.AddRange(((MsSqlTable)table).GenerateConstraints());
            result.Add(string.Empty);
        }

        foreach (var insert in _predefinedInserts)
        {
            result.AddRange(insert.GenerateText());
        }

        if (_predefinedInserts.Count != 0 && _fkConstraints.Count != 0)
        {
            result.Add(string.Empty);
        }

        foreach (var fkConstraint in _fkConstraints)
        {
            result.AddRange(fkConstraint.GenerateText());
        }

        return [.. result];
    }
}

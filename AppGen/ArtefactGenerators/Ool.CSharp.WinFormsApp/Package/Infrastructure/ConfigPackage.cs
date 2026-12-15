using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;

public class ConfigPackage : CSharpCodePackage
{
    private const string c_packageName = "Config";

    public ConfigPackage(DataPackage parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        //var msSqlTarget = package.ParentPackage.ParentPackage.Generator.MsSqlTarget;

        //if (msSqlTarget is not null)
        //{
        //    var dbSchema = ((ArtefactGeneratorSql)msSqlTarget.ArtefactGenerator).DBSchemaMetaModel;

        //    var entitySqlCorrespondence = dbSchema.TableAndSourceCorrespondences[entityDefinition.Id];
        //}

        foreach (var entityDef in parentPackage.ParentPackage.ParentPackage.DomainModel.AllEntityDefinitions)
        {

        }
    }

    public new DataPackage ParentPackage => (DataPackage)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

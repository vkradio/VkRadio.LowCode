using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Model;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

public class EntitySingleFile : CSComponentWMainClass
{
    public EntitySingleFile(ModelPackage package, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage, bool supportNullRefTypes)
        : base(package, "DOTs.cs", $"{package.ParentPackage.RootNamespace}.Model.DOT")
    {
        _systemUsings.Add("System");
        _systemUsings.Add("System.Collections.Generic");
        _systemUsings.Add("System.Data");
        _systemUsings.Add("System.Data.Common");
        _userUsings.Add("orm.Db");
        _userUsings.Add($"{package.ParentPackage.RootNamespace}.Model.Storage");

        foreach (var entityDef in package.ParentPackage.ParentPackage.DomainModel.AllEntityDefinitions.Values)
        {
            EntityPackage.CreateEntityClass(this, entityDef, preferNaturalLanguageForComments, uiLanguage, supportNullRefTypes);
        }
    }
}

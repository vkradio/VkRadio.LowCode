using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Model;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

public class StorageSingleFile : CSComponentWMainClass
{
    public StorageSingleFile(ModelPackage package, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
        : base(package, "Storages.cs", $"{package.ParentPackage.RootNamespace}.Model.Storage")
    {
        _systemUsings.Add("System");
        _systemUsings.Add("System.Collections.Generic");
        _systemUsings.Add("System.Data.Common");
        _userUsings.Add($"{package.ParentPackage.RootNamespace}.Model.DOT");
        _userUsings.Add("VkRadio.LowCode.Libs.Orm");

        var dbModel = package.ParentPackage.ParentPackage.DbSchemaModel;

        foreach (var entityDef in package.ParentPackage.ParentPackage.DomainModel.AllEntityDefinitions.Values)
        {
            Storage.CreateStorageClass(this, entityDef, dbModel, preferNaturalLanguageForComments, supportNullableRefTypes);
        }
    }
}

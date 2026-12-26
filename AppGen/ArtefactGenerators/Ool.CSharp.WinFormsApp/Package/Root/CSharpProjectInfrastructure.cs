using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.ProjectRoot;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public class CSharpProjectInfrastructure : CSharpProjectAbstract
{
    private const string c_projectFolderName = "infrastructure";

    public CSharpProjectInfrastructure(CSharpSolution solution, Guid projectGuid, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(solution, c_projectFolderName, Guid.Empty)
    {
        RootNamespace = $"{NameHelper.NameToUnderscoreSeparatedName(solution.DomainModel.Names)}_base.Infrastructure";

        FullPath = Path.Combine(solution.FullPath, c_projectFolderName);

        DataPackage = new DataPackage(this, preferNaturalLanguageForComments, uiLanguage);
        _subpackages.Add(DataPackage.Name, DataPackage);

        ProjectFile = new ProjectFileInfrastructure(this);
        _components.Add(ProjectFile.Name, ProjectFile);
    }

    public new CSharpSolution ParentPackage => (CSharpSolution)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));

    public DataPackage DataPackage { get; private set; }
}

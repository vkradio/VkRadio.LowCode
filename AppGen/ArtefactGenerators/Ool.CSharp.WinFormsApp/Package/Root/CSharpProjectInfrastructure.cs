using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public class CSharpProjectInfrastructure : CSharpProjectAbstract
{
    private const string c_projectFolderName = "infrastructure";

    public CSharpProjectInfrastructure(CSharpSolution solution, Guid projectGuid, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(solution, c_projectFolderName, Guid.Empty)
    {
        FullPath = Path.Combine(solution.FullPath, c_projectFolderName);
    }

    public new CSharpSolution ParentPackage => (CSharpSolution)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

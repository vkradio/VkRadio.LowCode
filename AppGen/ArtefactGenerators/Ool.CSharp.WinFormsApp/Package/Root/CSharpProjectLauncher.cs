namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public class CSharpProjectLauncher : CSharpProjectAbstract
{
    private const string c_projectName = "launcher";

    public CSharpProjectLauncher(CSharpSolution miniSolution, Guid projectGuid)
        : base(miniSolution, c_projectName, projectGuid)
    {
        FullPath = Path.Combine(miniSolution.FullPath, c_projectName);
    }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.ProjectRoot;

public abstract class ProjectFile : ComponentWPredefinedCode
{
    public ProjectFile(CSharpProjectAbstract project, string? name = null)
        : base(project, $"{(name ?? project.RootNamespace)}.csproj")
    {
        EmitUtf8Bom = true;
    }
}

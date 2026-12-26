using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;
using VkRadio.LowCode.Libs.Utils;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

/// <summary>
/// File &lt;name&gt;.sln - VStudio&amp;s solution description
/// </summary>
public class Solution : ComponentWPredefinedCode
{
    private static string SolutionNameWOExtention(CSharpSolution solutionPackage) =>
        Domain.Names.NameHelper.NameToUnderscoreSeparatedName(solutionPackage.DomainModel.Names);

    private string[] GetConfigBatch(Guid projectId)
    {
        var result = new string[]
        {
            "\t\t{{{0}}}.Debug|Any CPU.ActiveCfg = Debug|Any CPU",
            "\t\t{{{0}}}.Debug|Any CPU.Build.0 = Debug|Any CPU",
            "\t\t{{{0}}}.Release|Any CPU.ActiveCfg = Release|Any CPU",
            "\t\t{{{0}}}.Release|Any CPU.Build.0 = Release|Any CPU"
        };

        var guidStr = projectId.ToString().ToUpper();

        for (var i = 0; i < result.Length; i++)
        {
            result[i] = string.Format(result[i], guidStr);
        }

        return result;
    }

    public Solution(CSharpSolution rootPackage)
        : base(rootPackage, $"{SolutionNameWOExtention(rootPackage)}.sln")
    {
        var generator = rootPackage.Generator;
        var cSharpAppTarget = rootPackage.Generator.Target;

        EmitUtf8Bom = true;

        string? svnRelPath = null;

        if (!string.IsNullOrEmpty(generator.Target.Project.SvnWcRootPath))
        {
            svnRelPath = FileHelper.GetRelativePath(rootPackage.FullPath + "\\", generator.Target.Project.SvnWcRootPath);

            if (svnRelPath.Length > 0 && svnRelPath[svnRelPath.Length - 1] == '\\')
            {
                svnRelPath = svnRelPath.Substring(0, svnRelPath.Length - 1);
            }
        }

        _predefinedCode.Add(string.Empty);
        _predefinedCode.Add($"Microsoft Visual Studio Solution File, Format Version 17.00");
        _predefinedCode.Add($"# Visual Studio 14");
        _predefinedCode.Add($"VisualStudioVersion = 17.14.37806.7");
        _predefinedCode.Add($"MinimumVisualStudioVersion = 10.0.40219.1");
        _predefinedCode.AddRange(generator.LibsParams.GenerateSolutionProjectsEntryLines(rootPackage.FullPath));
        _predefinedCode.Add($"Project(\"{{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}}\") = \"{SolutionNameWOExtention(rootPackage)}_base\", \"base\\{SolutionNameWOExtention(rootPackage)}_base.csproj\", \"{{{rootPackage.BaseProject.ProjectGuid.ToString().ToUpper()}}}\"");
        _predefinedCode.Add($"EndProject");

        if (rootPackage.InfrastructureProject is not null)
        {
            _predefinedCode.Add($"Project(\"{{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}}\") = \"{SolutionNameWOExtention(rootPackage)}_base.Infrastructure\", \"infrastructure\\{SolutionNameWOExtention(rootPackage)}_base.Infrastructure.csproj\", \"{{{rootPackage.InfrastructureProject.ProjectGuid.ToString().ToUpper()}}}\"");
            _predefinedCode.Add($"EndProject");
        }

        _predefinedCode.Add($"Project(\"{{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}}\") = \"{SolutionNameWOExtention(rootPackage)}_extension\", \"extension\\{SolutionNameWOExtention(rootPackage)}_extension.csproj\", \"{{{rootPackage.ExtensionProject.ProjectGuid.ToString().ToUpper()}}}\"");
        _predefinedCode.Add($"EndProject");
        _predefinedCode.Add($"Project(\"{{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}}\") = \"{SolutionNameWOExtention(rootPackage)}_launcher\", \"launcher\\{SolutionNameWOExtention(rootPackage)}_launcher.csproj\", \"{{{rootPackage.LauncherProject.ProjectGuid.ToString().ToUpper()}}}\"");
        _predefinedCode.Add($"EndProject");
        _predefinedCode.Add($"Global");
        _predefinedCode.Add($"\tGlobalSection(SolutionConfigurationPlatforms) = preSolution");
        _predefinedCode.Add($"\t\tDebug|Any CPU = Debug|Any CPU");
        _predefinedCode.Add($"\t\tRelease|Any CPU = Release|Any CPU");
        _predefinedCode.Add($"\tEndGlobalSection");
        _predefinedCode.Add($"\tGlobalSection(ProjectConfigurationPlatforms) = postSolution");
        _predefinedCode.AddRange(generator.LibsParams.GenerateSolutionProjectsConfigBatchLines(GetConfigBatch));
        _predefinedCode.AddRange(GetConfigBatch(rootPackage.BaseProject.ProjectGuid));

        if (rootPackage.InfrastructureProject is not null)
        {
            _predefinedCode.AddRange(GetConfigBatch(rootPackage.InfrastructureProject.ProjectGuid));
        }

        _predefinedCode.AddRange(GetConfigBatch(rootPackage.ExtensionProject.ProjectGuid));
        _predefinedCode.AddRange(GetConfigBatch(rootPackage.LauncherProject.ProjectGuid));
        _predefinedCode.Add($"\tEndGlobalSection");
        _predefinedCode.Add($"\tGlobalSection(SolutionProperties) = preSolution");
        _predefinedCode.Add($"\t\tHideSolutionNode = FALSE");
        _predefinedCode.Add($"\tEndGlobalSection");

        var nestedProjectsPreSolutionLines = generator.LibsParams.GenerateNestedProjectsPreSolutionLines().ToList();

        if (nestedProjectsPreSolutionLines.Count != 0)
        {
            _predefinedCode.Add($"\tGlobalSection(NestedProjects) = preSolution");
            _predefinedCode.AddRange(nestedProjectsPreSolutionLines);
            _predefinedCode.Add($"\tEndGlobalSection");
        }

        _predefinedCode.Add($"\tGlobalSection(ExtensibilityGlobals) = postSolution");
        _predefinedCode.Add($"\t\tVisualSVNWorkingCopyRoot = {svnRelPath}");
        _predefinedCode.Add($"\tEndGlobalSection");
        _predefinedCode.Add($"EndGlobal");
    }
}

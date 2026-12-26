using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.DotNetVersions;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.ProjectRoot;

public class ProjectFileInfrastructure : ProjectFile
{
    public ProjectFileInfrastructure(CSharpProjectInfrastructure projectPackage)
        : base(projectPackage, $"{NameHelper.NameToUnderscoreSeparatedName(projectPackage.ParentPackage.DomainModel.Names)}_base.Infrastructure")
    {
        LastLineWNewLine = true;

        var generator = (ArtefactGeneratorCSharpClassic)projectPackage.ParentPackage.ArtefactGenerationTarget.ArtefactGenerator;

        _predefinedCode.Add($"<Project Sdk=\"Microsoft.NET.Sdk\">");
        _predefinedCode.Add(string.Empty);
        _predefinedCode.Add("  <PropertyGroup>");
        _predefinedCode.Add($"    <TargetFramework>{TargetFramework.VersionToTfm(generator.DotNetVersion)}</TargetFramework>");
        _predefinedCode.Add($"    <Nullable>enable</Nullable>");
        _predefinedCode.Add("  </PropertyGroup>");

        _predefinedCode.Add(string.Empty);

        _predefinedCode.Add("  <ItemGroup>");
        _predefinedCode.Add("    <PackageReference Include=\"Microsoft.EntityFrameworkCore\" />");
        _predefinedCode.Add("    <PackageReference Include=\"Microsoft.EntityFrameworkCore.Relational\" />");
        _predefinedCode.Add("    <PackageReference Include=\"Microsoft.EntityFrameworkCore.SqlServer\" />");
        _predefinedCode.Add("  </ItemGroup>");

        _predefinedCode.Add(string.Empty);

        _predefinedCode.Add("  <ItemGroup>");
        _predefinedCode.Add("    <ProjectReference Include=\"..\\..\\..\\..\\..\\..\\..\\_git\\VkRadio.Patterns.Guards\\VkRadio.Patterns.Guards.csproj\" />");
        _predefinedCode.Add("    <ProjectReference Include=\"..\\..\\..\\..\\..\\..\\..\\_git\\VkRadio.Patterns.Repository\\Repository\\VkRadio.Patterns.Repository.csproj\" />");
        _predefinedCode.Add("    <ProjectReference Include=\"..\\..\\..\\..\\..\\..\\..\\_git\\VkRadio.Patterns.Repository\\Repository.EfCore\\VkRadio.Patterns.Repository.EfCore.csproj\" />");
        _predefinedCode.Add("    <ProjectReference Include=\"..\\..\\..\\..\\..\\..\\..\\_git\\VkRadio.Patterns.Specification\\Specification\\VkRadio.Patterns.Specification.csproj\" />");
        _predefinedCode.Add($"    <ProjectReference Include=\"..\\base\\{NameHelper.NameToUnderscoreSeparatedName(Package.ParentPackage.DomainModel.Names)}_base.csproj\" />");
        _predefinedCode.Add("  </ItemGroup>");

        _predefinedCode.Add(string.Empty);

        _predefinedCode.Add("</Project>");
    }

    public new CSharpProjectInfrastructure Package => (CSharpProjectInfrastructure)base.Package;
}

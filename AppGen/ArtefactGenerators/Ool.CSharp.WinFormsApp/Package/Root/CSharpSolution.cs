using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public class CSharpSolution : ProjectPackage
{
    private readonly NaturalLanguageEnum _preferNaturalLanguageForComments;

    private readonly NaturalLanguageEnum _uiLanguage;

    private readonly bool _supportHiDpi;

    /// <summary>
    /// Increment ProjectGuid of &quot;base&quot; project to generate ProjectGuid
    /// of &quot;extension&quot; project
    /// </summary>
    /// <param name="guid">ProjectGuid of &quot;base&quot; project</param>
    /// <returns>ProjectGuid of &quot;extension&quot; project</returns>
    private Guid SimpleIncrementGuid(Guid guid)
    {
        var extIdBytes = guid.ToByteArray();
        var byteVal = extIdBytes[extIdBytes.Length - 1];
        byteVal++;
        extIdBytes[^1] = (byte)(byteVal % 255);
        return new Guid(extIdBytes);
    }

    /// <summary>
    /// Public constructor for partial pre-initializing
    /// </summary>
    /// <param name="cSharpGenerator">C# artefacts generator</param>
    /// <param name="dbSchemaModel">Database schema model</param>
    public CSharpSolution(
        ArtefactGeneratorCSharpClassic cSharpGenerator,
        DBSchemaDomainModel dbSchemaModel,
        NaturalLanguageEnum preferNaturalLanguageForComments,
        NaturalLanguageEnum uiLanguage,
        bool supportHiDpi
    ) : base(cSharpGenerator.Target.Project.DomainModel, cSharpGenerator.Target, dbSchemaModel)
    {
        _preferNaturalLanguageForComments = preferNaturalLanguageForComments;

        _uiLanguage = uiLanguage;

        _supportHiDpi = supportHiDpi;

        Generator = cSharpGenerator;

        var projectId = ArtefactGenerationTarget.Id;
        BaseProject = new CSharpProjectBase(this, projectId, _preferNaturalLanguageForComments, _uiLanguage, _supportHiDpi);
        _subpackages.Add(BaseProject.Name, BaseProject);

        InfrastructureProject = new CSharpProjectInfrastructure(this, Guid.Empty, _preferNaturalLanguageForComments, _uiLanguage);
        _subpackages.Add(InfrastructureProject.Name, InfrastructureProject);

        projectId = SimpleIncrementGuid(projectId);
        ExtensionProject = new CSharpProjectExtension(this, projectId);
        _subpackages.Add(ExtensionProject.Name, ExtensionProject);

        projectId = SimpleIncrementGuid(projectId);
        LauncherProject = new CSharpProjectLauncher(this, projectId);
        _subpackages.Add(LauncherProject.Name, LauncherProject);

        MiniSolutionDescriptor = new Solution(this);
        _components.Add(MiniSolutionDescriptor.Name, MiniSolutionDescriptor);
    }

    public ArtefactGeneratorCSharpClassic Generator { get; private set; }

    public Solution MiniSolutionDescriptor { get; private set; }

    public CSharpProjectBase BaseProject { get; private set; }

    public CSharpProjectInfrastructure? InfrastructureProject { get; private set; }

    public CSharpProjectExtension ExtensionProject { get; private set; }

    public CSharpProjectLauncher LauncherProject { get; private set; }
}

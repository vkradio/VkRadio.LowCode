using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.ProjectRoot;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Gui;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Model;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;

public class CSharpProjectBase : CSharpProjectAbstract
{
    private const string c_projectName = "base";

    public CSharpProjectBase(CSharpSolution solution, Guid projectGuid, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage, bool supportHiDpi)
        : base(solution, c_projectName, projectGuid)
    {
        FullPath = Path.Combine(solution.FullPath, c_projectName);

        if (!solution.Generator.ProjectFileInModernSdkStyle)
        {
            PropertiesPackage = new PropertiesPackageBase(this);
            _subpackages.Add(PropertiesPackage.Name, PropertiesPackage);
        }

        ModelPackage = new ModelPackage(this, preferNaturalLanguageForComments, uiLanguage);
        _subpackages.Add(ModelPackage.Name, ModelPackage);

        GuiPackage = new GuiPackage(this, preferNaturalLanguageForComments, uiLanguage, supportHiDpi);
        _subpackages.Add(GuiPackage.Name, GuiPackage);

        if (solution.Generator.SupportEfCore)
        {
            EntitiesPackage = new EntitiesPackage(this, preferNaturalLanguageForComments, uiLanguage);
            _subpackages.Add(EntitiesPackage.Name, EntitiesPackage);
        }

        ProjectFile = solution.Generator.ProjectFileInModernSdkStyle
            ? new ProjectFileBaseSdkStyleFormat(this)
            : new ProjectFileBaseLegacyFormat(this);
        _components.Add(ProjectFile.Name, ProjectFile);
    }

    new public CSharpSolution ParentPackage => (CSharpSolution)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));

    new public PropertiesPackageBase? PropertiesPackage { get; private set; }

    public ModelPackage ModelPackage { get; private set; }

    public GuiPackage GuiPackage { get; private set; }

    public EntitiesPackage? EntitiesPackage { get; private set; }
}

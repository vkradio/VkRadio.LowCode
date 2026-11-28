using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Root;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.ProjectRoot;

public class FrmMainComponentGroup
{
    CSComponentWMainClass _mainComponent;

    public FrmMainComponentGroup(CSharpProjectExtension package, NaturalLanguageEnum preferNaturalLanguageForComments)
    {
        _mainComponent = new CSComponentWMainClass(package, "FRM_Main.cs", package.RootNamespace);

        package.AddComponent(_mainComponent);

        var cls = new CSClass(
            "FRM_Main",
            _mainComponent,
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Главная форма приложения" : "App main window"),
            "Form",
            true
        );
        _mainComponent.AddClass(cls, true);
    }
    
    public CSComponentWMainClass MainComponent => _mainComponent;
}

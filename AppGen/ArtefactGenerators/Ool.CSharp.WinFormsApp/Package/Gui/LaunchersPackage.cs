using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;
using VkRadio.LowCode.AppGen.Domain.Names;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Gui;

public class LaunchersPackage : PackNS.Package
{
    private const string c_packageName = "Launchers";

    public LaunchersPackage(GuiPackage parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        var mm = ParentPackage.ParentPackage.ParentPackage.DomainModel;
        var dbMM = ParentPackage.ParentPackage.ParentPackage.DbSchemaModel;

        // For each data object type definition create a component with a corresponding class
        var entityDefs = mm.AllEntityDefinitions.Values;

        foreach (var entDef in entityDefs)
        {
            var typeName = CSharpHelper.GenerateEntityClassName(entDef);
            var uilName = "Uil" + typeName;

            var component = new CSComponentWMainClass(this, $"{uilName}.cs", $"{ParentPackage.ParentPackage.RootNamespace}.Gui.Launchers")
            {
                EntityDefinition = entDef,
            };
            _components.Add(component.Name, component);
            var rootNamespace = ParentPackage.ParentPackage.RootNamespace;
            component.AddUserUsing(string.Format("{0}.Gui.Elements", rootNamespace));
            component.AddUserUsing(string.Format("{0}.Gui.Lists", rootNamespace));
            component.AddUserUsing(string.Format("{0}.Model.Storage", rootNamespace));
            component.AddUserUsing("VkRadio.LowCode.Libs.Gui.WinForms");
            component.AddUserUsing("VkRadio.LowCode.Libs.Orm");

            var cls = new CSClass(
                uilName,
                component,
                new XmlComment((preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Запускальщик средств UI для объектов " : "UI launcher for objects ") + NameHelper.GetLocalNameUpperCase(entDef.Names, preferNaturalLanguageForComments)),
                "UILauncher"
            );
            component.AddClass(cls, true);

            var ctor = new CSConstructor(
                cls,
                new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Конструктор запускальщика" : "Launcher constructor"),
                ElementVisibilityClassic.Public
            );
            cls.AddConstructor(CSharpHelper.GenerateMethodKey(ctor), ctor);
            ctor.BodyStrings.Add(string.Format("_storage = StorageRegistry.Instance.{0}Storage;", typeName));
            ctor.BodyStrings.Add(string.Format("_dotName = \"{0}\";", NameHelper.EncodeCSharpText(NameHelper.GetLocalNameUpperCase(entDef.Names, uiLanguage))));

            var methodCard = new CSMethod(
                cls,
                "CreateDOCard",
                new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Создание карточки элемента" : "Create a card of an element (data object)"),
                ElementVisibilityClassic.Protected,
                new CSharpReferenceTechnicalType(false, "DOCard", false),
                "override",
                new List<string>
                {
                    string.Format("DOP{0} panel = new DOP{0}();", typeName),
                    "DOCard card = new DOCard(_storage, in_o, _dotName, panel);",
                    "return card;"
                },
                null,
                false,
                false
            );
            var param = new CSParameter("in_o", new CSharpReferenceTechnicalType(false, "DbMappedDOT", false));
            methodCard.Params.Add(param.Name, param);
            cls.AddMethod(CSharpHelper.GenerateMethodKey(methodCard), methodCard);

            var methodList = new CSMethod(
                cls,
                "CreateDOList",
                new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Создание списка элементов" : "Create a list of elements (data objects)"),
                ElementVisibilityClassic.Protected,
                new CSharpReferenceTechnicalType(false, "DOList", false),
                "override",
                new List<string>
                {
                    string.Format("return new DOL{0}();", typeName)
                },
                null,
                false,
                false
            );
            cls.AddMethod(CSharpHelper.GenerateMethodKey(methodList), methodList);
        }
    }

    public new GuiPackage ParentPackage => (GuiPackage)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

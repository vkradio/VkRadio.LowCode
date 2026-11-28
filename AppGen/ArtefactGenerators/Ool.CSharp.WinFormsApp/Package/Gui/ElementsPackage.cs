using VkRadio.LowCode.AppGen.ArtefactGenerators.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Gui;

public class ElementsPackage : PackNS.Package
{
    private const string c_packageName = "Elements";

    Dictionary<string, CSComponentWMainClass> _mainComponents = [];
    Dictionary<string, ComponentWPredefinedCode> _designerComponents = [];
    Dictionary<string, ComponentWPredefinedCode> _resxComponents = [];

    const int c_widgetWidth = 305;
    const int c_textWidgetWidth = c_widgetWidth * 2;
    const int c_panelWidth = c_textWidgetWidth + 3;
    const int c_checkBoxOffset = 3;

    #region Generate a main component of an element card
    /// <summary>
    /// Create a string of a method call for calculating of table objects amount
    /// </summary>
    /// <param name="propertyName">Document object type class property</param>
    /// <returns></returns>
    private static string PropertyNameToCountMethod(string propertyName) => "Get" + propertyName.Substring(0, propertyName.Length - 9) + "Count()";

    private static List<CSharpHelper.PropertyWidgetDescriptor> GenerateConstructor(
        CSClass cSharpClass,
        EntityDefinition entityDef,
        List<CSharpHelper.PropertyWidgetDescriptor> clearProps,
        List<CSharpHelper.PropertyWidgetDescriptor> selectProps,
        List<CSharpHelper.PropertyWidgetDescriptor> cardProps,
        List<CSharpHelper.PropertyWidgetDescriptor> listProps,
        NaturalLanguageEnum preferNaturalLanguageForComments,
        NaturalLanguageEnum uiLanguage
    )
    {
        var wDescs = new List<CSharpHelper.PropertyWidgetDescriptor>();

        var ctor = new CSConstructor(
            cSharpClass,
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Конструктор панели редактирования/просмотра объекта данных" : "Constructor of a view/edit card of a data object"),
            ElementVisibilityClassic.Public,
            null,
            null,
            null,
            false,
            false
        );
        cSharpClass.AddConstructor(CSharpHelper.GenerateMethodKey(ctor), ctor);

        ctor.BodyStrings.Add("InitializeComponent();");
        ctor.BodyStrings.Add(string.Empty);

        foreach (var propDef in entityDef.PropertyDefinitions.Values)
        {
            var wDesc = CSharpHelper.GenerateWidgetDescForProperty(propDef, preferNaturalLanguageForComments, uiLanguage);
            wDescs.Add(wDesc);

            if (!(propDef.FunctionalType is PFTLink))
            {
                if (wDesc.WidgetName[..3] == "SF_")
                {
                    ctor.BodyStrings.Add(string.Format("{0}.ValueChanged += (s, e) => AnyValueChanged(s, e);", wDesc.WidgetName));
                }
                else if (wDesc.WidgetName[..4] == "CHK_")
                {
                    ctor.BodyStrings.Add(string.Format("{0}.CheckStateChanged += (s, e) => AnyValueChanged(s, e);", wDesc.WidgetName));
                }
                else
                {
                    throw new GeneratorException(string.Format("Unsupported widget prefix (name: {0}).", wDesc.WidgetName));
                }
            }
            else
            {
                var propClassName = NameHelper.NamesToPascalCase(propDef.Names);

                ctor.BodyStrings.Add(string.Format("{0}.ValueChanged += (s, e) => AnyValueChanged(s, e);", wDesc.WidgetName));

                if (!(propDef.FunctionalType is PFTBackReferencedTable || propDef.FunctionalType is PFTTablePart))
                {
                    ctor.BodyStrings.Add(string.Format("{0}.ClearClick += (s, e) => {{ ClearValue{1}(); }};", wDesc.WidgetName, wDesc.PropertyName));
                    clearProps.Add(wDesc);

                    ctor.BodyStrings.Add(string.Format("{0}.SelectClick += (s, e) => {{ SelectValue{1}(); }};", wDesc.WidgetName, wDesc.PropertyName));
                    ctor.BodyStrings.Add(string.Format("{0}.QuickSelectClick += (s, e) => {{ QuickSelectValue{1}(); }};", wDesc.WidgetName, wDesc.PropertyName));
                    selectProps.Add(wDesc);

                    ctor.BodyStrings.Add(string.Format("{0}.CardClick += (s, e) => {{ Card{1}(); }};", wDesc.WidgetName, wDesc.PropertyName));
                    cardProps.Add(wDesc);
                }
                else
                {
                    ctor.BodyStrings.Add(string.Format("{0}.SelectClick += (s, e) => {{ ListValue{1}(); }};", wDesc.WidgetName, wDesc.PropertyName));
                    listProps.Add(wDesc);
                }
            }
        }

        return wDescs;
    }

    private static void GenerateMethodSyncFromEntity(CSClass cSharpClass, EntityDefinition entityDef, List<CSharpHelper.PropertyWidgetDescriptor> widgetDescs, NaturalLanguageEnum preferNaturalLanguageForComments)
    {
        var method = new CSMethod(
            cSharpClass,
            "SyncFromDOT",
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Синхронизация виджета из данных объекта" : "Synchronize widget content from object data"),
            ElementVisibilityClassic.Public,
            null,
            "override",
            null,
            null,
            false,
            false
        );

        var param = new CSParameter("in_o", new CSharpReferenceTechnicalType(false, "DbMappedDOT", false));
        method.Params.Add(param.Name, param);
        cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);

        var className = NameHelper.NamesToPascalCase(entityDef.Names);

        method.BodyStrings.Add(string.Format("{0} o = ({1})in_o;", className, className));
        method.BodyStrings.Add(string.Empty);

        foreach (var wDesc in widgetDescs)
        {
            if (wDesc.WidgetName[..3] == "SF_")
            {
                method.BodyStrings.Add(string.Format("{0}.SetValue(o.{1});", wDesc.WidgetName, wDesc.PropertyName));
            }
            else if (wDesc.WidgetName[..4] == "CHK_")
            {
                method.BodyStrings.Add(string.Format("{0}.Checked = o.{1};", wDesc.WidgetName, wDesc.PropertyName));
            }
            else if (wDesc.WidgetName[..4] == "SEL_")
            {
                var value = wDesc.PropertyName;

                if (wDesc.PropertyDefinition.FunctionalType is PFTBackReferencedTable ||
                    wDesc.PropertyDefinition.FunctionalType is PFTTablePart)
                {
                    value = PropertyNameToCountMethod(value);
                }

                method.BodyStrings.Add(string.Format("{0}.SetValue(o.{1});", wDesc.WidgetName, value));
            }
            else
            {
                throw new GeneratorException(string.Format("Unsupported widget prefix (name: {0}).", wDesc.WidgetName));
            }
        }
    }

    private static void GenerateMethodSyncToEntity(CSClass cSharpClass, EntityDefinition entityDef, List<CSharpHelper.PropertyWidgetDescriptor> widgetDescs, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
    {
        var className = NameHelper.NamesToPascalCase(entityDef.Names);

        var method = new CSMethod(
            cSharpClass,
            "SyncToDOT",
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Синхронизация виджета из данных объекта" : "Synchronize widget content from object data"),
            ElementVisibilityClassic.Public,
            new CSharpReferenceTechnicalType(supportNullableRefTypes, TypeEnum.String, true),
            "override",
            new List<string>
            {
                string.Format("{0} o = ({1})in_o;", className, className),
                string.Empty
            },
            null,
            false,
            false
        );

        var param = new CSParameter("in_o", new CSharpReferenceTechnicalType(false, "DbMappedDOT", false));
        method.Params.Add(param.Name, param);
        cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);

        var propSetted = false;

        foreach (var wDesc in widgetDescs)
        {
            if (wDesc.WidgetName[..3] == "SF_")
            {
                var type = wDesc.PropertyDefinition.GetPredefinedType()!.Value;
                var isNullable = wDesc.PropertyDefinition.FunctionalType.Nullable;
                var typeNameForMethod = type.ToLiteral().CapitalizeFirst();

                var gettingMethod = string.Format(
                    "GetValueAs{0}{1}({2})",
                    typeNameForMethod,
                    isNullable ? "Nullable" : string.Empty,
                    !isNullable && typeNameForMethod != "String"
                        ? string.Format("o.{0}", NameHelper.EncodeCSharpText(wDesc.PropertyName))
                        : string.Empty
                );

                method.BodyStrings.Add(string.Format("o.{0} = {1}.{2};", wDesc.PropertyName, wDesc.WidgetName, gettingMethod));
                propSetted = true;
            }
            else if (wDesc.WidgetName[..4] == "CHK_")
            {
                method.BodyStrings.Add(string.Format("o.{0} = {1}.Checked;", wDesc.PropertyName, wDesc.WidgetName));
                propSetted = true;
            }
            else if (wDesc.WidgetName[..4] == "SEL_")
            {
                // Do nothing
            }
            else
            {
                throw new ApplicationException(string.Format("Unsupported widget prefix (name: {0}).", wDesc.WidgetName));
            }
        }

        if (propSetted)
        {
            method.BodyStrings.Add(string.Empty);
        }

        method.BodyStrings.Add("return null;");
    }

    private static void GenerateMethodsForClearProps(CSClass cSharpClass, List<CSharpHelper.PropertyWidgetDescriptor> clearProps, NaturalLanguageEnum preferNaturalLanguageForComments)
    {
        var entityClassName = clearProps.Count != 0
            ? NameHelper.NamesToPascalCase(clearProps[0].PropertyDefinition.OwnerDefinition.Names)
            : string.Empty;

        foreach (var wDesc in clearProps)
        {
            var method = new CSMethod(
                cSharpClass,
                string.Format(string.Format("ClearValue{0}", wDesc.PropertyName)),
                new XmlComment(string.Format(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Очистка свойства {0}" : "Clear properties of {0}", wDesc.WidgetCaption)),
                ElementVisibilityClassic.Private,
                null,
                null,
                new List<string>
                {
                    string.Format("{0} o = ({0})_dataObject;", entityClassName),
                    string.Format("o.{0} = null;", wDesc.PropertyName),
                    string.Format("{0}.SetValue(o.{1});", wDesc.WidgetName, wDesc.PropertyName)
                },
                null,
                false,
                false
            );
            cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        }
    }

    private static void GenerateMethodsForSelectProps(CSClass cSharpClass, List<CSharpHelper.PropertyWidgetDescriptor> selectProps, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
    {
        var entityClassName = selectProps.Count != 0
            ? NameHelper.NamesToPascalCase(selectProps[0].PropertyDefinition.OwnerDefinition.Names)
            : string.Empty;

        foreach (var wDesc in selectProps)
        {
            var method = new CSMethod(
                cSharpClass,
                string.Format(string.Format("SelectValue{0}", wDesc.PropertyName)),
                new XmlComment(string.Format(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Выбор значения свойства {0}" : "Select value of {0}", wDesc.WidgetCaption)),
                ElementVisibilityClassic.Private,
                null,
                null,
                new List<string>
                {
                    string.Format("using (Form frm = UiRegistry.Instance.Uil{0}.CreateList(true, null))", wDesc.PropertyClass),
                    "{",
                    "    if (frm.ShowDialog(this) == DialogResult.OK)",
                    "    {",
                    string.Format("        {0} o = ({0})_dataObject;", entityClassName),
                    string.Empty,
                    string.Format("        o.{0} = ({1})((DOListForm)frm).SelectedValue{2};", wDesc.PropertyName, wDesc.PropertyClass, supportNullableRefTypes ? "!" : string.Empty),
                    string.Format("        {0}.SetValue(o.{1});", wDesc.WidgetName, wDesc.PropertyName),
                    string.Empty,
                    string.Format("        var qSelectList = UiRegistry.Instance.QuickSelectStorage.GetRowsForDOT(\"{0}\");", wDesc.PropertyClass),
                    string.Format("        var row = QuickSelectStorage.GetRowById(qSelectList, o.{0}{1}.Id{1}.Value);", wDesc.PropertyName, supportNullableRefTypes ? "!" : string.Empty),
                    "        if (row == null)",
                    string.Format("            row = new QuickSelectStorage.SelectableRow() {{ Id = o.{0}.Id.Value, Name = o.{0}.ToString() }};", wDesc.PropertyName),
                    "        else",
                    string.Format("            row.Name = o.{0}.ToString();", wDesc.PropertyName),
                    "        QuickSelectStorage.SetFirstRow(qSelectList, row);",
                    string.Format("        UiRegistry.Instance.QuickSelectStorage.SaveList(\"{0}\", qSelectList);", wDesc.PropertyClass),
                    "    }",
                    "}"
                },
                null,
                false,
                false
            );
            cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        }
    }

    private static void GenerateMethodsForQuickSelectProps(CSClass cSharpClass, List<CSharpHelper.PropertyWidgetDescriptor> selectProps, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
    {
        var entityClassName = selectProps.Count != 0
            ? NameHelper.NamesToPascalCase(selectProps[0].PropertyDefinition.OwnerDefinition.Names)
            : string.Empty;

        var emptyCaption = uiLanguage == NaturalLanguageEnum.Ru
            ? "пусто"
            : "empty";

        foreach (var wDesc in selectProps)
        {
            var method = new CSMethod(
                cSharpClass,
                string.Format(string.Format("QuickSelectValue{0}", wDesc.PropertyName)),
                new XmlComment(string.Format(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Быстрый выбор значения свойства {0}" : "Quick select values of property {0}", wDesc.WidgetCaption)),
                ElementVisibilityClassic.Private,
                null,
                null,
                new List<string>
                {
                    string.Format("var qSelectList = UiRegistry.Instance.QuickSelectStorage.GetRowsForDOT(\"{0}\");", wDesc.PropertyClass),
                    "ContextMenuStrip cmnu = new ContextMenuStrip();",
                    "ToolStripMenuItem mi;",
                    "if (qSelectList.Count == 0)",
                    "{",
                    "    mi = new ToolStripMenuItem() { Text = \"" + emptyCaption + "\", Enabled = false };",
                    "    cmnu.Items.Add(mi);",
                    "}",
                    "else",
                    "{",
                    "    foreach (QuickSelectStorage.SelectableRow row in qSelectList)",
                    "    {",
                    "        mi = new ToolStripMenuItem() { Text = row.Name, Tag = row };",
                    string.Format("        mi.Click += MI_QuickSelectValue{0}_Click;", wDesc.PropertyName),
                    "        cmnu.Items.Add(mi);",
                    "    }",
                    "}",
                    "cmnu.Show(Control.MousePosition.X, Control.MousePosition.Y);"
                },
                null,
                false,
                false
            );
            cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        }
    }

    private static void GenerateMethodsForQuickSelectPropsMIClick(CSClass cSharpClass, List<CSharpHelper.PropertyWidgetDescriptor> selectProps, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage, bool supportNullableRefTypes)
    {
        var entityClassName = selectProps.Count != 0
            ? NameHelper.NamesToPascalCase(selectProps[0].PropertyDefinition.OwnerDefinition.Names)
            : string.Empty;

        var messageCaption = uiLanguage == NaturalLanguageEnum.Ru ? "Сообщение" : "Message";
        var objDoesNotExistsText = uiLanguage == NaturalLanguageEnum.Ru ? "Этот объект больше не существует." : "This object does not exist anymore.";

        foreach (var wDesc in selectProps)
        {
            var method = new CSMethod(
                cSharpClass,
                string.Format(string.Format("MI_QuickSelectValue{0}_Click", wDesc.PropertyName)),
                new XmlComment(string.Format(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Быстрый выбор значения свойства {0} - нажатие пункта меню" : "Quick select values of property {0} - click a menu item", wDesc.WidgetCaption)),
                ElementVisibilityClassic.Private,
                null,
                null,
                new List<string>
                {
                    string.Format("var qSelectList = UiRegistry.Instance.QuickSelectStorage.GetRowsForDOT(\"{0}\");", wDesc.PropertyClass),
                    string.Empty,
                    $"ToolStripMenuItem mi = (ToolStripMenuItem)sender{TypeHelper.Exclamation(supportNullableRefTypes)};",
                    $"QuickSelectStorage.SelectableRow row = (QuickSelectStorage.SelectableRow)mi.Tag{(supportNullableRefTypes ? "!" : string.Empty)};",
                    "Guid id = row.Id;",
                    string.Format("var selectedValue = StorageRegistry.Instance.{0}Storage.Restore(id) as {0};", wDesc.PropertyClass),
                    "if (selectedValue == null)",
                    "{",
                    "    MessageBox.Show(this, \"" + objDoesNotExistsText + "\", \"" + messageCaption + "\", MessageBoxButtons.OK, MessageBoxIcon.Information);",
                    "    QuickSelectStorage.RemoveRow(qSelectList, id);",
                    string.Format("    UiRegistry.Instance.QuickSelectStorage.SaveList(\"{0}\", qSelectList);", wDesc.PropertyClass),
                    "    return;",
                    "}",
                    string.Empty,
                    string.Format("{0} o = ({0})_dataObject;", entityClassName),
                    string.Format("o.{0} = selectedValue;", wDesc.PropertyName),
                    string.Format("SEL_{0}.SetValue(o.{0});", wDesc.PropertyName),
                    string.Empty,
                    "QuickSelectStorage.SetFirstRow(qSelectList, row);",
                    string.Format("UiRegistry.Instance.QuickSelectStorage.SaveList(\"{0}\", qSelectList);", wDesc.PropertyClass)
                },
                null,
                false,
                false
            );

            var param = new CSParameter("sender", new CSharpReferenceTechnicalType(supportNullableRefTypes, TypeEnum.Object, true));
            method.Params.Add(param.Name, param);
            param = new CSParameter("e", new CSharpReferenceTechnicalType(supportNullableRefTypes, "EventArgs", false));
            method.Params.Add(param.Name, param);
            cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        }
    }

    private static void GenerateMethodsForListProps(CSClass cSharpClass, List<CSharpHelper.PropertyWidgetDescriptor> listProps, NaturalLanguageEnum preferNaturalLanguageForComments)
    {
        var entityClassName = listProps.Count != 0
            ? NameHelper.NamesToPascalCase(listProps[0].PropertyDefinition.OwnerDefinition.Names)
            : string.Empty;

        foreach (var wDesc in listProps)
        {
            var method = new CSMethod(
                cSharpClass,
                string.Format(string.Format("ListValue{0}", wDesc.PropertyName)),
                new XmlComment(string.Format(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Просмотр табличной части свойства {0}" : "View a table part of a property {0}", wDesc.WidgetCaption)),
                ElementVisibilityClassic.Private,
                null,
                null,
                null,
                null,
                false,
                false
            );
            cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);

            string? fieldName = null; // NameHelper.NameToUnderscoreSeparatedName(wDesc.PropertyDefinition.Names) + "_id";
            var backRefTable = wDesc.PropertyDefinition.FunctionalType as PFTBackReferencedTable;
            if (backRefTable is not null)
            {
                fieldName = NameHelper.NameToUnderscoreSeparatedName(backRefTable.RelationshipReference.OwnerPropertyDefinition.Names);
            }
            else
            {
                var tablePart = wDesc.PropertyDefinition.FunctionalType as PFTTablePart;

                if (tablePart is not null)
                {
                    fieldName = NameHelper.NameToUnderscoreSeparatedName(tablePart.RelationshipTable.PropertyDefinitionInTable.Names);
                }
                else
                {
                    throw new GeneratorException(string.Format("Unsupported PropertyFunctionalType {0} for list (PropertyDefinition Id {1}).", wDesc.PropertyDefinition.FunctionalType.GetType().Name, wDesc.PropertyDefinition.Id));
                }
            }

            fieldName += "_id";
            method.BodyStrings.Add(string.Format("FilterSimple fs = new FilterSimple(\"COALESCE(\\\"{0}\\\", '\" + Guid.NewGuid().ToString() + \"') = '\" + (_dataObject.Id.HasValue ? _dataObject.Id.Value : Guid.Empty).ToString() + \"'\", null);", fieldName));
            method.BodyStrings.Add(string.Empty);
            method.BodyStrings.Add(string.Format("using (Form frm = UiRegistry.Instance.Uil{0}.CreateList(false, fs))", wDesc.PropertyClass));
            method.BodyStrings.Add("    frm.ShowDialog(this);");
            method.BodyStrings.Add(string.Format("{0} o = ({0})_dataObject;", entityClassName));
            method.BodyStrings.Add(string.Format("{0}.SetValue(o.{1});", wDesc.WidgetName, PropertyNameToCountMethod(wDesc.PropertyName)));
        }
    }

    private static void GenerateMethodsForCardProps(CSClass cSharpClass, List<CSharpHelper.PropertyWidgetDescriptor> cardProps, NaturalLanguageEnum preferNaturalLanguageForComments)
    {
        var entityClassName = cardProps.Count != 0
            ? NameHelper.NamesToPascalCase(cardProps[0].PropertyDefinition.OwnerDefinition.Names)
            : string.Empty;

        foreach (var wDesc in cardProps)
        {
            var method = new CSMethod(
                cSharpClass,
                string.Format(string.Format("Card{0}", wDesc.PropertyName)),
                new XmlComment(string.Format(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Просмотр подробностей свойства {0}" : "View details of a property {0}", wDesc.WidgetCaption)),
                ElementVisibilityClassic.Private,
                null,
                null,
                new List<string>
                {
                    string.Format("{0} o = ({0})_dataObject;", entityClassName),
                    string.Empty,
                    string.Format("if (o.{0} == null)", wDesc.PropertyName),
                    "{",
                    "    MessageBox.Show(this, c_noWayNoObjectSelected, c_captionFault, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);",
                    "    return;",
                    "}",
                    string.Empty,
                    string.Format("DbMappedDOT refObject = (DbMappedDOT)o.{0}.Clone();", wDesc.PropertyName),
                    string.Format("using (ICardForm frm = UiRegistry.Instance.Uil{0}.CreateCard(refObject))", wDesc.PropertyClass),
                    "{",
                    "    ((Form)frm).ShowDialog(this);",
                    "    if (frm.Changed)",
                    "    {",
                    //string.Format("        o.{0} = ({1})refObject;", wDesc.PropertyName, wDesc.PropertyClass),
                    "        o.ResetCachedRefProperties();",
                    string.Format("        {0}.UpdateValue(refObject);", wDesc.WidgetName),
                    "    }",
                    "}"
                },
                null,
                false,
                false
            );
            cSharpClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        }
    }
    #endregion

    #region Generating a *.Designer component of an element card
    private static IEnumerable<string> GenerateWidgetConstructions(IReadOnlyList<string> predefinedCode, List<CSharpHelper.PropertyWidgetDescriptor> widgetDescs)
    {
        var result = new List<string>();

        foreach (var wDesc in widgetDescs)
        {
            result.Add(string.Format("            this.{0} = new {1}();", wDesc.WidgetName, wDesc.WidgetType));
        }

        return result;
    }

    private static IEnumerable<string> SetupWidgetParameters(IList<CSharpHelper.PropertyWidgetDescriptor> widgetDescs, IReadOnlyList<string> predefinedCode, out int out_formHeight)
    {
        const int c_widgetHeight = 37;
        const int c_widgetVertGap = 6;
        const int c_multilineRows = 6;

        int widgetTop = 3;
        int tabIndex = 20;

        var resultLines = new List<string>();

        foreach (var wDesc in widgetDescs)
        {
            var isBoolProp = wDesc.WidgetName.IndexOf("CHK_") == 0;
            var canSelectString = wDesc.CanSelect ? "true" : "false";
            var captionPropName = isBoolProp ? "Text" : "Caption";
            var isMultiline = wDesc.PropertyDefinition.FunctionalType is PFTText;

            var widgetHeight = isMultiline
                ? c_multilineRows * 20 + 17
                : c_widgetHeight;

            resultLines.Add("            // ");
            resultLines.Add(string.Format("            // {0}", wDesc.WidgetName));
            resultLines.Add("            // ");
            resultLines.Add(string.Format("            this.{0}.{1} = \"{2}\";", wDesc.WidgetName, captionPropName, NameHelper.EncodeCSharpText(wDesc.WidgetCaption)));

            if (wDesc.WidgetName.IndexOf("SEL_") == 0)
            {
                resultLines.Add(string.Format("            this.{0}.EnabledCard = {1};", wDesc.WidgetName, canSelectString));
                resultLines.Add(string.Format("            this.{0}.EnabledClear = {1};", wDesc.WidgetName, canSelectString));
                resultLines.Add(string.Format("            this.{0}.EnabledSelect = true;", wDesc.WidgetName));
                resultLines.Add(string.Format("            this.{0}.EnabledQuickSelect = {1};", wDesc.WidgetName, canSelectString));
            }

            var posOffset = isBoolProp
                ? c_checkBoxOffset
                : 0;

            resultLines.Add(string.Format("            this.{0}.Location = new System.Drawing.Point({1}, {2});", wDesc.WidgetName, posOffset, widgetTop));
            resultLines.Add(string.Format("            this.{0}.Name = \"{0}\";", wDesc.WidgetName));

            if (isMultiline)
            {
                resultLines.Add(string.Format("            this.{0}.Multiline = true;", wDesc.WidgetName));
                resultLines.Add(string.Format("            this.{0}.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;", wDesc.WidgetName));
            }

            if (wDesc.PropertyDefinition.FunctionalType is PFTMoney)
            {
                var pftMoney = (PFTMoney)wDesc.PropertyDefinition.FunctionalType;
                resultLines.Add(string.Format("            this.{0}.TreatAsDecimal = true;", wDesc.WidgetName));
                resultLines.Add(string.Format("            this.{0}.DecimalPositions = {1};", wDesc.WidgetName, pftMoney.DecimalPositions));
            }

            var sizeWidth = isMultiline
                ? c_textWidgetWidth
                : (isBoolProp
                    ? (c_widgetWidth - c_checkBoxOffset)
                    : c_widgetWidth
                );

            resultLines.Add(string.Format("            this.{0}.Size = new System.Drawing.Size({1}, {2});", wDesc.WidgetName, sizeWidth, widgetHeight));
            resultLines.Add(string.Format("            this.{0}.TabIndex = {1};", wDesc.WidgetName, tabIndex));

            if (wDesc.WidgetName.IndexOf("SEL_") == 0)
            {
                resultLines.Add(string.Format("            this.{0}.UseCard = {1};", wDesc.WidgetName, canSelectString));
                resultLines.Add(string.Format("            this.{0}.UseClear = {1};", wDesc.WidgetName, canSelectString));
                resultLines.Add(string.Format("            this.{0}.UseSelect = true;", wDesc.WidgetName));
                resultLines.Add(string.Format("            this.{0}.UseQuickSelect = {1};", wDesc.WidgetName, canSelectString));
            }

            if (!isBoolProp)
            {
                resultLines.Add(string.Format("            this.{0}.Value = \"\";", wDesc.WidgetName));
            }

            widgetTop += widgetHeight + c_widgetVertGap;
            tabIndex++;
        }

        out_formHeight = widgetTop;

        return resultLines;
    }
    #endregion

    public ElementsPackage(GuiPackage parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage, bool supportNullableRefTypes)
        : base(parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        var mm = ParentPackage.ParentPackage.ParentPackage.DomainModel;
        var dbMM = ParentPackage.ParentPackage.ParentPackage.DbSchemaModel;

        // For each entity type definition create a component with a corresponding class
        var entityDefs = mm.AllEntityDefinitions.Values;

        foreach (var entityDef in entityDefs)
        {
            var name = CSharpHelper.GenerateEntityClassName(entityDef);
            var formName = "DOP" + name;

            #region Main component of a card
            var panComponent = new CSComponentWMainClass(this, $"{formName}.cs", $"{ParentPackage.ParentPackage.RootNamespace}.Gui.Elements")
            {
                EntityDefinition = entityDef
            };
            _components.Add(panComponent.Name, panComponent);
            _mainComponents.Add(panComponent.Name, panComponent);
            panComponent.AddSystemUsing("System");
            panComponent.AddSystemUsing("System.Collections.Generic");
            panComponent.AddSystemUsing("System.Windows.Forms");
            panComponent.AddUserUsing(string.Format("{0}.Model.DOT", ParentPackage.ParentPackage.RootNamespace));
            panComponent.AddUserUsing(string.Format("{0}.Model.Storage", ParentPackage.ParentPackage.RootNamespace));
            panComponent.AddUserUsing("VkRadio.LowCode.Libs.Gui.WinForms");
            panComponent.AddUserUsing("VkRadio.LowCode.Libs.Orm");

            var panClass = new CSClass(
                formName,
                panComponent,
                new XmlComment((preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Панель (карточка) редактирования объекта " : "Panel (card) for editing an object ") + NameHelper.GetLocalNameUpperCase(entityDef.Names, preferNaturalLanguageForComments)),
                "DOEditPanel",
                true
            );
            panComponent.AddClass(panClass, true);

            List<CSharpHelper.PropertyWidgetDescriptor>
                clearProps = [],
                selectProps = [],
                cardProps = [],
                listProps = [];

            // 1. Generate constructor
            List<CSharpHelper.PropertyWidgetDescriptor> wDescs = GenerateConstructor(panClass, entityDef, clearProps, selectProps, cardProps, listProps, preferNaturalLanguageForComments, uiLanguage);

            // 2. Generate method SyncFromDOT
            GenerateMethodSyncFromEntity(panClass, entityDef, wDescs, preferNaturalLanguageForComments);

            // 3. Generate method SyncToDOT
            GenerateMethodSyncToEntity(panClass, entityDef, wDescs, preferNaturalLanguageForComments, supportNullableRefTypes);

            // 4. Generate methods for work with reference properties
            GenerateMethodsForClearProps(panClass, clearProps, preferNaturalLanguageForComments);
            GenerateMethodsForSelectProps(panClass, selectProps, preferNaturalLanguageForComments, supportNullableRefTypes);
            GenerateMethodsForQuickSelectProps(panClass, selectProps, preferNaturalLanguageForComments, uiLanguage);
            GenerateMethodsForQuickSelectPropsMIClick(panClass, selectProps, preferNaturalLanguageForComments, uiLanguage, supportNullableRefTypes);
            GenerateMethodsForListProps(panClass, listProps, preferNaturalLanguageForComments);
            GenerateMethodsForCardProps(panClass, cardProps, preferNaturalLanguageForComments);
            #endregion

            #region *.Designer component
            var designerComponent = new ComponentWPredefinedCode(this, $"{formName}.Designer.cs")
            {
                EmitUtf8Bom = true,
                LastLineWNewLine = true
            };
            _components.Add(designerComponent.Name, designerComponent);
            _designerComponents.Add(designerComponent.Name, designerComponent);

            designerComponent.AppendPredefinedCodeLine(string.Format("namespace {0}.Gui.Elements", ParentPackage.ParentPackage.RootNamespace));
            designerComponent.AppendPredefinedCodeLine("{");
            designerComponent.AppendPredefinedCodeLine(string.Format("    partial class {0}", formName));
            designerComponent.AppendPredefinedCodeLine("    {");
            designerComponent.AppendPredefinedCodeLine("        /// <summary> ");
            designerComponent.AppendPredefinedCodeLine("        /// Required designer variable.");
            designerComponent.AppendPredefinedCodeLine("        /// </summary>");
            designerComponent.AppendPredefinedCodeLine("        private System.ComponentModel.IContainer components = null;");
            designerComponent.AppendPredefinedCodeLine(string.Empty);
            designerComponent.AppendPredefinedCodeLine("        /// <summary> ");
            designerComponent.AppendPredefinedCodeLine("        /// Clean up any resources being used.");
            designerComponent.AppendPredefinedCodeLine("        /// </summary>");
            designerComponent.AppendPredefinedCodeLine("        /// <param name=\"disposing\">true if managed resources should be disposed; otherwise, false.</param>");
            designerComponent.AppendPredefinedCodeLine("        protected override void Dispose(bool disposing)");
            designerComponent.AppendPredefinedCodeLine("        {");
            designerComponent.AppendPredefinedCodeLine("            if (disposing && (components != null))");
            designerComponent.AppendPredefinedCodeLine("            {");
            designerComponent.AppendPredefinedCodeLine("                components.Dispose();");
            designerComponent.AppendPredefinedCodeLine("            }");
            designerComponent.AppendPredefinedCodeLine("            base.Dispose(disposing);");
            designerComponent.AppendPredefinedCodeLine("        }");
            designerComponent.AppendPredefinedCodeLine(string.Empty);
            designerComponent.AppendPredefinedCodeLine("        #region Component Designer generated code");
            designerComponent.AppendPredefinedCodeLine(string.Empty);
            designerComponent.AppendPredefinedCodeLine("        /// <summary> ");
            designerComponent.AppendPredefinedCodeLine("        /// Required method for Designer support - do not modify ");
            designerComponent.AppendPredefinedCodeLine("        /// the contents of this method with the code editor.");
            designerComponent.AppendPredefinedCodeLine("        /// </summary>");
            designerComponent.AppendPredefinedCodeLine("        private void InitializeComponent()");
            designerComponent.AppendPredefinedCodeLine("        {");

            // 1. Create widgets for properties
            designerComponent.AppendPredefinedCode(GenerateWidgetConstructions(designerComponent.PredefinedCode, wDescs));

            designerComponent.AppendPredefinedCodeLine("            this.SuspendLayout();");

            // 2. Setting up parameters of properties
            designerComponent.AppendPredefinedCode(SetupWidgetParameters(wDescs, designerComponent.PredefinedCode, out var formHeight));
            formHeight += 42;
            designerComponent.AppendPredefinedCodeLine("            // ");
            designerComponent.AppendPredefinedCodeLine(string.Format("            // {0}", formName));
            designerComponent.AppendPredefinedCodeLine("            // ");
            designerComponent.AppendPredefinedCodeLine("            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);");
            designerComponent.AppendPredefinedCodeLine("            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;");

            // 3. Add widgets to a form
            foreach (var wDesc in wDescs)
            {
                designerComponent.AppendPredefinedCodeLine(string.Format("            this.Controls.Add(this.{0});", wDesc.WidgetName));
            }

            designerComponent.AppendPredefinedCodeLine(string.Format("            this.Name = \"{0}\";", formName));
            designerComponent.AppendPredefinedCodeLine(string.Format("            this.Size = new System.Drawing.Size({0}, {1});", c_panelWidth, formHeight));
            designerComponent.AppendPredefinedCodeLine("            this.ResumeLayout(false);");
            designerComponent.AppendPredefinedCodeLine(string.Empty);
            designerComponent.AppendPredefinedCodeLine("        }");
            designerComponent.AppendPredefinedCodeLine(string.Empty);
            designerComponent.AppendPredefinedCodeLine("        #endregion");
            designerComponent.AppendPredefinedCodeLine(string.Empty);

            // 4. Declare class fields for widgets
            foreach (var wDesc in wDescs)
            {
                designerComponent.AppendPredefinedCodeLine(string.Format("        private {0} {1};", wDesc.WidgetType, wDesc.WidgetName));
            }

            designerComponent.AppendPredefinedCodeLine("    }");
            designerComponent.AppendPredefinedCodeLine("}");
            #endregion

            #region Card resource component
            var resxComponent = new CardResourceComponent(this, formName + ".resx");
            _components.Add(resxComponent.Name, resxComponent);
            _resxComponents.Add(resxComponent.Name, resxComponent);
            #endregion
        }
    }

    public new GuiPackage ParentPackage => (GuiPackage)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));

    public IDictionary<string, CSComponentWMainClass> MainComponents => _mainComponents;

    public IDictionary<string, ComponentWPredefinedCode> DesignerComponents => _designerComponents;

    public IDictionary<string, ComponentWPredefinedCode> ResxComponents => _resxComponents;
}

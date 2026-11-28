using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Component;
using PackNS = VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

public class ListDesignerComponent : ComponentWPredefinedCode
{
    public ListDesignerComponent(PackNS.Package package, string className, string rootNamespace)
        : base(package, $"{className}.Designer.cs", new List<string>
        {
            $"namespace {rootNamespace}.Gui.Lists",
            "{",
           $"    partial class {className}",
            "    {",
            "        /// <summary> ",
            "        /// Required designer variable.",
            "        /// </summary>",
            "        private System.ComponentModel.IContainer components = null;",
            "",
            "        /// <summary> ",
            "        /// Clean up any resources being used.",
            "        /// </summary>",
            "        /// <param name=\"disposing\">true if managed resources should be disposed; otherwise, false.</param>",
            "        protected override void Dispose(bool disposing)",
            "        {",
            "            if (disposing && (components != null))",
            "            {",
            "                components.Dispose();",
            "            }",
            "            base.Dispose(disposing);",
            "        }",
            "",
            "        #region Component Designer generated code",
            "",
            "        /// <summary> ",
            "        /// Required method for Designer support - do not modify ",
            "        /// the contents of this method with the code editor.",
            "        /// </summary>",
            "        private void InitializeComponent()",
            "        {",
            "            components = new System.ComponentModel.Container();",
            "            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;",
            "        }",
            "",
            "        #endregion",
            "    }",
            "}"
        })
    {
        EmitUtf8Bom = true;
        LastLineWNewLine = true;
    }
}

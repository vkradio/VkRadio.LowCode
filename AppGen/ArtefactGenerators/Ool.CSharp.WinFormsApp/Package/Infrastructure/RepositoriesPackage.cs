using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Infrastructure;

public class RepositoriesPackage : CSharpCodePackage
{
    private const string c_packageName = "Repositories";

    public RepositoriesPackage(DataPackage parentPackage, NaturalLanguageEnum preferNaturalLanguageForComments, NaturalLanguageEnum uiLanguage)
        : base(parentPackage, c_packageName, Path.Combine(parentPackage.FullPath, c_packageName))
    {
        ComponentGenerationContext = new ModernComponentGenerationContext(fileScopedNamespace: true);

        foreach (var entity in parentPackage
            .ParentPackage
            .ParentPackage
            .DomainModel
            .AllEntityDefinitions
            .Values
            .Where(x => x.PropertyDefinitions.Any(prop => prop.Value.FunctionalType is IPFTTable))
        )
        {
            var repoComponent = new EntityRepositoryComponent(this, entity);
            AddComponent(repoComponent);
        }
    }

    public new DataPackage ParentPackage => (DataPackage)(base.ParentPackage ?? throw new InvalidOperationException($"{nameof(base.ParentPackage)} not set"));
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core.Package;

/// <summary>
/// Source code model of abstract object oriented language for containing package (project directory)
/// </summary>
public class ProjectPackage : Package
{
    /// <summary>
    /// Constructor with enforced parameters
    /// </summary>
    /// <param name="domainModel">Domain (business) model</param>
    /// <param name="in_artefactGenerator">Artefact generator</param>
    public ProjectPackage(DomainModel domainModel, Target target, DBSchemaDomainModel dbSchemaModel)
        : base(
            null,
            new DirectoryInfo(
                GuardRule.Forbid.Null(target, nameof(target)).OutputPath!
            ).Name,
            GuardRule.Forbid.NullOrEmpty(target.OutputPath, nameof(target), $"{nameof(target)}.{nameof(target.OutputPath)} is null or empty")
        )
    {
        DomainModel = GuardRule.Forbid.Null(domainModel, nameof(domainModel));
        ArtefactGenerationTarget = target;
        DbSchemaModel = GuardRule.Forbid.Null(dbSchemaModel, nameof(dbSchemaModel));
    }

    /// <summary>
    /// Domain (business) model
    /// </summary>
    public DomainModel DomainModel { get; protected set; }

    /// <summary>
    /// Database schema model
    /// </summary>
    public DBSchemaDomainModel DbSchemaModel { get; protected set; }

    /// <summary>
    /// Artefact generation target
    /// </summary>
    public Target ArtefactGenerationTarget { get; protected set; }
}

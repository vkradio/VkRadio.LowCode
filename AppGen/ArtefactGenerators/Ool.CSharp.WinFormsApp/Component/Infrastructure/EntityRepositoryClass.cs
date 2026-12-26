using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Infrastructure;

public class EntityRepositoryClass : CSClass
{
    public EntityRepositoryClass(EntityRepositoryComponent component, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComments)
        : base(
            entityDefinition.GetRepositoryName(),
            component,
            null,
            $"EfCoreRepository<{entityDefinition.GetEntityName()}>, IAsyncRepository<{entityDefinition.GetEntityName()}>", // Here instead of IAsyncRepository<T> we probably need to use I{Entity}Repository
            true
        )
    {
        var ctor = new CSConstructor(
            this,
            null,
            ElementVisibilityClassic.Public,
            ": base(dbContextFactory)",
            [],
            [new CSParameter("dbContextFactory", new CSharpReferenceTechnicalType(true, "IDbContextFactory<DbContext>", false))],
            false,
            false
        );
        AddConstructor(ctor);

        var tableProps = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is IPFTTable)
            .ToList();

        if (tableProps.Count != 0)
        {
            var updateCoreAsyncMethod = new CSMethod(
                this,
                "UpdateCoreAsync",
                null,
                ElementVisibilityClassic.Protected,
                new CSharpReferenceTechnicalType(true, "System.Threading.Tasks.Task", false),
                "override async",
                null,
                [
                    new CSParameter("dbContext", new CSharpReferenceTechnicalType(true, "DbContext", false)),
                    new CSParameter("entity", new CSharpReferenceTechnicalType(true, entityDefinition.GetEntityName(), false)),
                    new CSParameter("cancellationToken", new CSharpReferenceTechnicalType(true, "CancellationToken", false), "default")
                ],
                false,
                false
            );
            AddMethod(updateCoreAsyncMethod);

            foreach (var prop in tableProps)
            {
                var propName = prop.GetPropertyName();
                var propEntity = prop.GetEntityName();

                updateCoreAsyncMethod.AddBodyString("entity");
                updateCoreAsyncMethod.AddBodyString($"{CSharpHelper.C_TAB}.Move{propName}ToDeletion()");
                updateCoreAsyncMethod.AddBodyString($"{CSharpHelper.C_TAB}.ToList()");
                updateCoreAsyncMethod.AddBodyString($"{CSharpHelper.C_TAB}.ForEach(x => dbContext.Set<{propEntity}>().Remove(x));");
                updateCoreAsyncMethod.AddBodyString(string.Empty);
            }

            updateCoreAsyncMethod.AddBodyString("await base.UpdateCoreAsync(dbContext, entity, cancellationToken);");
        }
    }
}

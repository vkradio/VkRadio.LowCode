using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class PublicCtor : CSConstructor
{
    public PublicCtor(CSClass entityClass, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComments)
        : base(
            entityClass,
            new XmlComment((languageForComments == NaturalLanguageEnum.Ru ? "Создание нового объекта " : "Create a new object ") + NameHelper.GetLocalNameUpperCase(entityDefinition.Names, languageForComments)),
            ElementVisibilityClassic.Public,
            null,
            null,
            null,
            false,
            false
        )
    {
        // 1.1. Create non-table parameters
        var nonTableParams = CommonCode.CreateNonTableParams(entityDefinition).ToList();

        // 1.2. Create table parameters
        var tableParams = entityDefinition
            .PropertyDefinitions
            .Values
            .Where(x => x.FunctionalType is IPFTTable)
            .Select(x => new
            {
                PropertyDefinition = x,
                Param = (CSParameter)new TableParameter(x)
            })
            .ToList();

        nonTableParams
            .Select(x => x.Param)
            .Concat(tableParams.Select(x => x.Param))
            .ToList()
            .ForEach(x => AddParameter(x));

        // 2.1. Create assignments of non-table parameters to properties
        var nonTablePropAssignments = CommonCode.CreateNonTablePropAssignments(nonTableParams);
        AddBodyStrings(nonTablePropAssignments);

        // 2.2. Create assignments of table parameters to fields
        foreach (var par in tableParams)
        {
            if (_bodyStrings.Any())
            {
                AddBodyString(string.Empty);
            }

            var propDef = par.PropertyDefinition;
            var paramName = par.Param.Name;
            var fieldName = $"_{paramName}";

            AddBodyString($"GuardRule.Allow.UniqueIds({paramName}, nameof({paramName}));");
            AddBodyString($"GuardRule.Forbid.ZeroIds({paramName}, nameof({paramName}));");
            AddBodyString($"{fieldName} = [.. {paramName} ?? []];");
        }
    }
}

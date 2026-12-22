using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class UpdateMethod : CSMethod
{
    public UpdateMethod(CSClass entityClass, EntityDefinition entityDefinition, NaturalLanguageEnum languageForComments)
        : base(
            entityClass,
            "Update",
            new XmlComment((languageForComments == NaturalLanguageEnum.Ru ? "Обновление объекта " : "Update object ") + NameHelper.GetLocalNameUpperCase(entityDefinition.Names, languageForComments)),
            ElementVisibilityClassic.Public,
            null,
            null,
            null,
            null,
            false,
            false
        )
    {
        // 1. Create non-table parameters
        var nonTableParams = CommonCode.CreateNonTableParams(entityDefinition).ToList();

        nonTableParams
            .Select(x => x.Param)
            .ToList()
            .ForEach(x => AddParameter(x));

        // 2. Create property assignments
        var nonTablePropAssignments = CommonCode.CreateNonTablePropAssignments(nonTableParams);

        AddBodyStrings(nonTablePropAssignments);
    }
}

using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component.Entities;

public class DeleteFromDbMethod : CSMethod
{
    public DeleteFromDbMethod(CSClass entityClass, IPropertyDefinition propertyDefinition)
        : base(
            entityClass,
            $"Move{propertyDefinition.GetPropertyName()}ToDeletion",
            null,
            ElementVisibilityClassic.Public,
            new CSharpReferenceTechnicalType(true, $"IEnumerable<{propertyDefinition.GetEntityName()!}>", false),
            null,
            [
                $"var del = new List<{propertyDefinition.GetEntityName()}>({propertyDefinition.GetFieldNameToDelete()});",
                $"{propertyDefinition.GetFieldNameToDelete()}.Clear();",
                "return del;"
            ],
            null,
            false,
            false
        )
    {
    }
}

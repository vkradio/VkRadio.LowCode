using VkRadio.LowCode.AppGen.ArtefactGenerators.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Constant;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Class.Method;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.Core.Type;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Package.Model;
using VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;
using VkRadio.LowCode.AppGen.Domain;
using VkRadio.LowCode.AppGen.Domain.Names;
using VkRadio.LowCode.AppGen.Domain.PropertyDefinition.ConcreteFunctionalTypes;
using VkRadio.Patterns.Guards;

namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Ool.CSharp.WinFormsApp.Component;

public class Storage : CSComponentWMainClass
{
    private static string GetEntityClassName(EntityDefinition entityDefinition) => CSharpHelper.GenerateEntityClassName(GuardRule.Forbid.Null(entityDefinition, nameof(entityDefinition)));

    private static string GetStorageClassName(EntityDefinition entityDefinition) => GetStorageClassName(GetEntityClassName(entityDefinition));

    private static string GetStorageClassName(string entityClassName) => $"{GuardRule.Forbid.NullOrEmpty(entityClassName, nameof(entityClassName))}Storage";

    private static List<CSClassConstant> GenerateFieldConstants(
        TableAndEntityCorrespondence tableAndEntityCorrespondence,
        CSClass storageClass,
        List<int> decimalConstants,
        NaturalLanguageEnum preferNaturalLanguageForComments
    )
    {
        var result = new List<CSClassConstant>();

        foreach (var field in tableAndEntityCorrespondence.Table.AllFields)
        {
            if (field is PKSingle)
            {
                decimalConstants.Add(0);
                continue;
            }

            var vf = field as ValueField;
            var fk = field as ForeignKeyField;

            if (vf is null && fk is null)
            {
                throw new GeneratorException(string.Format(
                    "Table {0} contains ITableField {1} that is not of type ValueField or ForeignKeyField: {2}; PropertyDefinition Id = {3}.",
                    tableAndEntityCorrespondence.Table.Name,
                    field.Name,
                    field.GetType().Name,
                    tableAndEntityCorrespondence.PropertyCorrespondences[0].PropertyDefinition.Id
                ));
            }

            var c = new CSClassConstant(
                new CSharpReferenceTechnicalType(false, TypeEnum.String, false),
                true,
                string.Format("{0}{1}", NameHelper.NameToConstant(field.EntityPropertyCorrespondence!.PropertyDefinition.Names, false), fk != null ? "_ID" : string.Empty),
                string.Format("\"{0}\"", field.Name),
                new XmlComment(string.Format(
                    preferNaturalLanguageForComments == NaturalLanguageEnum.Ru
                        ? "Табличное поле {0} (вариант без кавычек)"
                        : "Table field {0} (variant without quot chars)",
                    NameHelper.GetLocalNameUpperCase(field.EntityPropertyCorrespondence.PropertyDefinition.Names, preferNaturalLanguageForComments)
                )),
                ElementVisibilityClassic.Public
            );
            storageClass.AddConstant(c);
            result.Add(c);

            c = new CSClassConstant(
                new CSharpReferenceTechnicalType(false, TypeEnum.String, false),
                true,
                string.Format("{0}{1}_Q", NameHelper.NameToConstant(field.EntityPropertyCorrespondence.PropertyDefinition.Names, false), fk != null ? "_ID" : string.Empty),
                string.Format("\"\\\"{0}\\\"\"", field.Name),
                new XmlComment(string.Format(
                    preferNaturalLanguageForComments == NaturalLanguageEnum.Ru
                        ? "Табличное поле {0} (вариант с кавычками)"
                        : "Table field {0} (variant with quot chars)",
                    NameHelper.GetLocalNameUpperCase(field.EntityPropertyCorrespondence.PropertyDefinition.Names, preferNaturalLanguageForComments)
                )),
                ElementVisibilityClassic.Public
            );
            storageClass.AddConstant(c);
            result.Add(c);

            var decimalPositions = 0;

            if (field.EntityPropertyCorrespondence.PropertyDefinition.FunctionalType is PFTMoney)
            {
                var pftMoney = (PFTMoney)field.EntityPropertyCorrespondence.PropertyDefinition.FunctionalType;

                if (pftMoney.DecimalPositions == 0)
                {
                    throw new GeneratorException(string.Format("Property {0} is PFTMoney but has 0 DecimalPositions.", field.EntityPropertyCorrespondence.PropertyDefinition.Id));
                }

                decimalPositions = pftMoney.DecimalPositions;
            }

            decimalConstants.Add(decimalPositions);
        }

        return result;
    }

    private static void GenerateConstructor(
        List<CSClassConstant> fieldConstants,
        CSClass storageClass,
        string entityClassName,
        string storageClassName,
        EntityDefinition entityDef,
        TableAndEntityCorrespondence tableAndDotCorrespondence,
        List<int> decimalConstants,
        NaturalLanguageEnum preferNaturalLanguageForComments,
        bool supportNullableRefTypes
    )
    {
        var ctor = new CSConstructor(
            storageClass,
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Конструктор хранилища" : "Storage constructor"),
            ElementVisibilityClassic.Public,
            " : base(dbProviderFactory)",
            null,
            null,
            false,
            false
        );
        storageClass.AddConstructor(CSharpHelper.GenerateMethodKey(ctor), ctor);

        var ctorParam = new CSParameter("dbProviderFactory", new CSharpReferenceTechnicalType(false, "IDbProviderFactory", false));
        ctor.Params.Add(ctorParam.Name, ctorParam);

        ctor.BodyStrings.Add(string.Format("_tableName = \"{0}\";", tableAndDotCorrespondence.Table.Name));
        ctor.BodyStrings.Add(string.Format("_tableNameQ = \"\\\"{0}\\\"\";", tableAndDotCorrespondence.Table.Name));

        foreach (var decConstant in decimalConstants)
        {
            ctor.BodyStrings.Add(string.Format("_decimalFields.Add({0});", decConstant));
        }

        #region Database fields
        ctor.BodyStrings.Add("_fields = new string[]");
        ctor.BodyStrings.Add("{");

        ctor.BodyStrings.Add(string.Format("{0}c_fieldId{1}", CSharpHelper.C_TAB, fieldConstants.Count > 0 ? "," : string.Empty));

        for (var i = 0; i < fieldConstants.Count; i += 2)
        {
            ctor.BodyStrings.Add(string.Format(
                "{0}{1}{2}",
                CSharpHelper.C_TAB,
                fieldConstants[i].Name,
                i != fieldConstants.Count - 1 ? "," : string.Empty
            ));
        }

        ctor.BodyStrings.Add("};");
        #endregion

        #region Database fields in human language
        ctor.BodyStrings.Add("_fieldsHuman = new string[]");
        ctor.BodyStrings.Add("{");

        ctor.BodyStrings.Add(string.Format("{0}\"id\"{1}", CSharpHelper.C_TAB, fieldConstants.Count > 0 ? "," : string.Empty));

        for (var i = 0; i < fieldConstants.Count; i += 2)
        {
            PropertyCorrespondence? corr = null;

            for (var j = 0; j < tableAndDotCorrespondence.PropertyCorrespondences.Count; j++)
            {
                var fc = fieldConstants[i].Value.Substring(1, fieldConstants[i].Value.Length - 2);

                if (tableAndDotCorrespondence.PropertyCorrespondences[j].TableField.Name == fc)
                {
                    corr = tableAndDotCorrespondence.PropertyCorrespondences[j];
                    break;
                }
            }
            
            var humanName = corr?.PropertyDefinition.Names[NaturalLanguageEnum.Ru].Replace("\"", "\\\"") ?? throw new GeneratorException($"Correspondence not found for {fieldConstants[i].Name}");

            ctor.BodyStrings.Add(string.Format(
                "{0}\"{1}\"{2}",
                CSharpHelper.C_TAB,
                humanName,
                i != fieldConstants.Count - 1 ? "," : string.Empty
            ));
        }

        ctor.BodyStrings.Add("};");
        #endregion

        ctor.BodyStrings.Add("InitParams();");

        // Fill an Id dictionary of predefined objects
        if (entityDef.PredefinedEntityInstances.Count != 0)
        {
            ctor.BodyStrings.Add(string.Empty);

            foreach (var pei in entityDef.PredefinedEntityInstances)
            {
                ctor.BodyStrings.Add(string.Format("_predefinedObjects.Add(new Guid(\"{0}\"), null{1});", pei.Id, supportNullableRefTypes ? "!" : string.Empty));
            }
        }

        #region Creating a default ordering
        bool reverseOrder;
        var orderByProperty = GeneralHelper.GetListSortProperty(entityDef, out reverseOrder);

        if (orderByProperty is not null)
        {
            var openingQuoteSymbol = tableAndDotCorrespondence.DBSchemaDomainModel.SchemaDeploymentScript.ObjectNameOpeningQuoteSymbol;

            if (openingQuoteSymbol == "\"")
            {
                openingQuoteSymbol = "\\" + openingQuoteSymbol;
            }

            var closingQuoteSymbol = tableAndDotCorrespondence.DBSchemaDomainModel.SchemaDeploymentScript.ObjectNameClosingQuoteSymbol;

            if (closingQuoteSymbol == "\"")
            {
                closingQuoteSymbol = "\\" + closingQuoteSymbol;
            }

            ctor.BodyStrings.Add(string.Format("_defaultOrderBy = \"{0}{1}{3}{2}\";", openingQuoteSymbol, NameHelper.NameToUnderscoreSeparatedName(orderByProperty.Names), reverseOrder ? " desc" : string.Empty, closingQuoteSymbol));
        }
        #endregion
    }
    
    private static void GenerateFillDOFromReader(CSClass storageClass, string entityClassName, TableAndEntityCorrespondence tableAndDotCorrespondence, NaturalLanguageEnum preferNaturalLanguageForComments)
    {
        #region Method heading
        var method = new CSMethod(
            storageClass,
            "FillDOFromReader",
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Заполнение свойств ОД из DbDataReader" : "Fill data object properties from DbDataReader"),
            ElementVisibilityClassic.Public,
            null,
            "override",
            null,
            null,
            false,
            false
        );

        var param = new CSParameter("in_reader", new CSharpReferenceTechnicalType(false, "DbDataReader", false));
        method.Params.Add(param.Name, param);

        param = new CSParameter("in_o", new CSharpReferenceTechnicalType(false, entityClassName, false));
        method.Params.Add(param.Name, param);

        storageClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        #endregion

        var entityDef = tableAndDotCorrespondence.EntityDefinition;

        for (var i = 1; i < tableAndDotCorrespondence.Table.AllFields.Count; i++)
        {
            var field = tableAndDotCorrespondence.Table.AllFields[i];

            var corr = tableAndDotCorrespondence
                .PropertyCorrespondences
                .First(x => x.TableField.Name == field.Name);

            var isId = false;
            var isNullable = corr.PropertyDefinition.FunctionalType.Nullable;
            string rightPart;

            if (!(corr.PropertyDefinition.FunctionalType is PFTLink))
            {
                if (corr.PropertyDefinition.FunctionalType is PFTBoolean)
                {
                    rightPart = $"_dbProviderFactory.ReadBool{(isNullable ? "Nullable" : string.Empty)}FromReader(in_reader, {i});";
                }
                else if (corr.PropertyDefinition.FunctionalType is PFTDateTime)
                {
                    rightPart = $"_dbProviderFactory.ReadDateTime{(isNullable ? "Nullable" : string.Empty)}FromReader(in_reader, {i});";
                }
                else if (corr.PropertyDefinition.FunctionalType is PFTDecimal)
                {
                    rightPart = $"_dbProviderFactory.ReadDecimal{(isNullable ? "Nullable" : string.Empty)}FromReader(in_reader, {i});";
                }
                else if (corr.PropertyDefinition.FunctionalType is PFTInteger)
                {
                    rightPart = $"_dbProviderFactory.ReadInt{(isNullable ? "Nullable" : string.Empty)}FromReader(in_reader, {i});";
                }
                else if (corr.PropertyDefinition.FunctionalType is PFTString)
                {
                    rightPart = $"_dbProviderFactory.ReadStringFromReader(in_reader, {i}, {(isNullable ? "true" : "false")});";
                }
                else if (corr.PropertyDefinition.FunctionalType is PFTUniqueCode)
                {
                    rightPart = $"_dbProviderFactory.ReadGuid{(isNullable ? "Nullable" : string.Empty)}FromReader(in_reader, {i});";
                }
                else
                {
                    throw new ApplicationException(string.Format("Unexpected non-reference PropertyFunctionalType {0} in PropertyDefinition Id {1} for constructing FillDOFromReader.", corr.PropertyDefinition.FunctionalType.GetType().Name, corr.PropertyDefinition.Id));
                }
            }
            else
            {
                if (corr.PropertyDefinition.FunctionalType is PFTBackReferencedTable ||
                    corr.PropertyDefinition.FunctionalType is PFTConnector ||
                    corr.PropertyDefinition.FunctionalType is PFTReferenceValue ||
                    corr.PropertyDefinition.FunctionalType is PFTTableOwner)
                {
                    isId = true;
                    rightPart = $"_dbProviderFactory.ReadGuid{(isNullable ? "Nullable" : string.Empty)}FromReader(in_reader, {i});";
                }
                else
                {
                    throw new ApplicationException(string.Format("Unexpected reference type: {0} in PropertyDefinition Id {1} when constructing values for FillDOFromReader.", corr.PropertyDefinition.FunctionalType.GetType().Name, corr.PropertyDefinition.Id));
                }
            }

            var propName = NameHelper.NamesToPascalCase(corr.PropertyDefinition.Names);

            if (isId)
            {
                propName += "Id";
            }

            method.BodyStrings.Add($"in_o.{propName} = {rightPart}");
        }
    }

    private static void GenerateFillParameters(CSClass storageClass, string entityClassName, TableAndEntityCorrespondence tableAndEntityCorrespondence, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
    {
        #region Method heading
        var method = new CSMethod(
            storageClass,
            "FillParameters",
            new XmlComment(preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Заполнение параметров для записи состояния ОД в БД" : "Fill parameters for writing the state of a data object to a database"),
            ElementVisibilityClassic.Protected,
            null,
            "override",
            null,
            null,
            false,
            false
        );

        var param = new CSParameter("in_params", new CSharpReferenceTechnicalType(false, "DbParameterCollection", false));
        method.Params.Add(param.Name, param);

        param = new CSParameter("in_o", new CSharpReferenceTechnicalType(false, entityClassName, false));
        method.Params.Add(param.Name, param);

        storageClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        #endregion

        var entityDef = tableAndEntityCorrespondence.EntityDefinition;

        for (var i = 1; i < tableAndEntityCorrespondence.Table.AllFields.Count; i++)
        {
            var field = tableAndEntityCorrespondence.Table.AllFields[i];

            var corr = tableAndEntityCorrespondence
                .PropertyCorrespondences
                .First(x => x.TableField.Name == field.Name);

            var typeEnumValue = corr.PropertyDefinition.GetPredefinedType(returnNullIfNotApplicable: true);
            string? propEntityClassName = null;
            var isNullable = corr.PropertyDefinition.FunctionalType.Nullable;
            var isId = !typeEnumValue.HasValue;
            CSharpTypeBase type;

            if (isId)
            {
                typeEnumValue = TypeEnum.Guid;
                propEntityClassName = corr.PropertyDefinition.GetEntityClassName();
                type = new CSharpValueType(TypeEnum.Guid, isNullable);
            }
            else
            {
                type = corr.PropertyDefinition.GetCSharpType(supportNullableRefTypes, true);
            }    

            var propName = NameHelper.NamesToPascalCase(corr.PropertyDefinition.Names);

            if (isId)
            {
                var propNameWOId = propName;
                propName += "Id";
                method.BodyStrings.Add(string.Format("if (!in_o.{0}Id.HasValue && in_o.{0} != null)", propNameWOId));
                method.BodyStrings.Add(CSharpHelper.C_TAB + string.Format("in_params.Add(_dbProviderFactory.CreateParameter(_parameters[{1}], in_o.{0}.Id!.Value, typeof(Guid), false));", propNameWOId, i));
                method.BodyStrings.Add("else");
                method.BodyStrings.Add(CSharpHelper.C_TAB + string.Format("in_params.Add(_dbProviderFactory.CreateParameter(_parameters[{0}], in_o.{1}{4}, typeof({2}), {3}));", i, propName, type.ToString(), isNullable ? "true" : "false", isNullable ? string.Empty : "!.Value"));
            }
            else
            {
                method.BodyStrings.Add(string.Format("in_params.Add(_dbProviderFactory.CreateParameter(_parameters[{0}], in_o.{1}, typeof({2}), {3}));", i, propName, type.ToString("nq"), isNullable ? "true" : "false"));
            }
        }
    }

    private static void GenerateRestoreByNameMethod(CSClass storageClass, string entityClassName, TableAndEntityCorrespondence tableAndEntityCorrespondence, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
    {
        // 1. Detect do the data object type has a field that corresponds to its name
        var candidate = tableAndEntityCorrespondence
            .PropertyCorrespondences
            .Where(x => x.PropertyDefinition.FunctionalType is PFTName)
            .Select(x => new
            {
                PropertyCorrespondence = x,
                Order = x.PropertyDefinition.FunctionalType.Unique
                    ? 0
                    : 1
            })
            .OrderBy(x => x.Order)
            .Select(x => x.PropertyCorrespondence)
            .FirstOrDefault();

        if (candidate is null) // If no name-field, then the method for extracting an object by name has no sense
        {
            return;
        }

        // 2. Create a method
        #region Method heading
        var propName = NameHelper.NamesToPascalCase(candidate.PropertyDefinition.Names, false);
        var constName = NameHelper.NameToConstant(candidate.PropertyDefinition.Names, false) + "_Q";
        var isSingle = candidate.PropertyDefinition.FunctionalType.Unique;
        var nameHuman = candidate.PropertyDefinition.Names[preferNaturalLanguageForComments][..1].ToUpper();

        if (candidate.PropertyDefinition.Names[preferNaturalLanguageForComments].Length > 1)
        {
            nameHuman += candidate.PropertyDefinition.Names[preferNaturalLanguageForComments][1..];
        }

        var method = new CSMethod(
            storageClass,
            $"ReadBy{NameHelper.NamesToPascalCase(candidate.PropertyDefinition.Names)}",
            new XmlComment(
                preferNaturalLanguageForComments == NaturalLanguageEnum.Ru
                ? $"Чтение {(isSingle ? "объекта" : "коллекции объектов")} по значению свойства {nameHuman}"
                : $"Reading {(isSingle ? "object" : "collection of objects")} by a value of a property {nameHuman}"
            ),
            ElementVisibilityClassic.Public,
            isSingle
                ? new CSharpReferenceDomainType(supportNullableRefTypes, entityClassName, true)
                : new CSharpReferenceDomainListType(supportNullableRefTypes, entityClassName),
            "virtual",
            null,
            null,
            false,
            false
        );

        var param = new CSParameter($"in_{propName}", new CSharpReferenceTechnicalType(false, TypeEnum.String, false));
        method.Params.Add(param.Name, param);

        param = new CSParameter($"in_transaction", new CSharpReferenceTechnicalType(supportNullableRefTypes, "DbTransaction", true), "null");
        method.Params.Add(param.Name, param);

        storageClass.AddMethod(CSharpHelper.GenerateMethodKey(method), method);
        #endregion

        method.BodyStrings.Add($"if (in_{propName} == null)");
        method.BodyStrings.Add($"    throw new ArgumentException(\"{propName}\");");
        method.BodyStrings.Add($"DbParameter[] dbParams = new DbParameter[] {{ _dbProviderFactory.CreateParameter(\"@in_{propName}\", in_{propName}, typeof(string), false) }};");
        method.BodyStrings.Add($"List<{entityClassName}> result = ReadAsCollection(");
        method.BodyStrings.Add($"    where: {constName} + \" = @in_{propName}\",");
        method.BodyStrings.Add($"    parameters: dbParams,");
        method.BodyStrings.Add($"    transaction: in_transaction");
        method.BodyStrings.Add($");");
        method.BodyStrings.Add($"return result{(isSingle ? ".Count != 0 ? result[0] : null" : string.Empty)};");
    }

    public static CSClass CreateStorageClass(CSComponentWMainClass component, EntityDefinition entityDefinition, DBSchemaDomainModel dbModel, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
    {
        var entityClassName = CSharpHelper.GenerateEntityClassName(entityDefinition);
        var storageClassName = entityClassName + "Storage";
        var correspondence = (TableAndEntityCorrespondence)dbModel.TableAndSourceCorrespondences[entityDefinition.Id];

        var storageClass = new CSClass(
            storageClassName,
            component,
            new XmlComment((preferNaturalLanguageForComments == NaturalLanguageEnum.Ru ? "Хранилище объектов " : "Storage of objects ") + NameHelper.GetLocalNameUpperCase(correspondence.EntityDefinition.Names, preferNaturalLanguageForComments)),
            $"DOStorage<{storageClassName}, {entityClassName}>",
            true
        );
        component.AddClass(storageClass, true);

        // Create constants corresponding to table fields
        var decimalConstants = new List<int>();
        var fieldConstants = GenerateFieldConstants(correspondence, storageClass, decimalConstants, preferNaturalLanguageForComments);

        // Create constructor
        GenerateConstructor(fieldConstants, storageClass, entityClassName, storageClassName, entityDefinition, correspondence, decimalConstants, preferNaturalLanguageForComments, supportNullableRefTypes);

        // FillDOFromReader method
        GenerateFillDOFromReader(storageClass, entityClassName, correspondence, preferNaturalLanguageForComments);

        // FillParameters method
        GenerateFillParameters(storageClass, entityClassName, correspondence, preferNaturalLanguageForComments, supportNullableRefTypes);

        // RestoreByName method, if applicable
        GenerateRestoreByNameMethod(storageClass, entityClassName, correspondence, preferNaturalLanguageForComments, supportNullableRefTypes);

        return storageClass;
    }

    public Storage(StoragePackage parentPackage, EntityDefinition entityDefinition, string rootNamespace, DBSchemaDomainModel dbModel, NaturalLanguageEnum preferNaturalLanguageForComments, bool supportNullableRefTypes)
        : base(parentPackage, $"{GetStorageClassName(entityDefinition)}.cs", $"{rootNamespace}.Model.Storage")
    {
        EntityDefinition = entityDefinition;

        _systemUsings.Add("System");
        _systemUsings.Add("System.Collections.Generic");
        _systemUsings.Add("System.Data.Common");
        _userUsings.Add($"{rootNamespace}.Model.DOT");
        _userUsings.Add("VkRadio.LowCode.Libs.Orm");

        var storageClass = CreateStorageClass(this, entityDefinition, dbModel, preferNaturalLanguageForComments, supportNullableRefTypes);
    }
}

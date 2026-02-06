using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Api.SharedModel.Models;

namespace ServiceBus.Dashboard.Api.Helpers
{
    public static class AssemblySwaggerHelper
    {

        private static bool IsMaxCircularRefReached(List<SwaggerAssemblyBasicInfoModel> list, int parentId, string typeName)
        {
            int occuranceCount = 0;
            for (int i = list.Count - 1; i > 0; i--)
            {
                if (list[i].Id == parentId)
                {
                    if (list[i].TypeName == typeName)
                        occuranceCount++;

                    parentId = list[i].ParentId.Value;
                }
            }
            return occuranceCount > 0;
        }

        public static List<SwaggerAssemblyBasicInfoModel> GetAssemblyProperties(Type obj, List<SwaggerAssemblyBasicInfoModel> list, ref int id, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true)
        {
            string temp;
            var properties = obj.GetProperties();
            foreach (var pi in properties)
            {
                if (isFirst)
                {
                    path = "";
                    parentId = 0;
                }

                if (pi.PropertyType.IsNonStringGenericEnumerable())
                {
                    AddToList(list, path, parentName, pi.Name, "array", parentId, id++, isFirst, "object", null, pi.PropertyType.GetGenericArguments()[0].Name, false);

                    if (IsMaxCircularRefReached(list, parentId.Value, pi.PropertyType.GetGenericArguments()[0].Name))
                        continue;

                    temp = parentName;
                    parentName = pi.Name;
                    path += $"{pi.Name}[*].";
                    GetAssemblyProperties(pi.PropertyType.GetGenericArguments()[0], list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                    path = JustifyPath(path);
                }
                else if (pi.PropertyType.IsNonStringArrayRefType())
                {
                    AddToList(list, path, parentName, pi.Name, "array", parentId, id++, isFirst, "object", null, pi.PropertyType.GetElementType().Name, false);

                    if (IsMaxCircularRefReached(list, parentId.Value, pi.PropertyType.GetElementType().Name))
                        continue;

                    temp = parentName;
                    parentName = pi.Name;
                    path += $"{pi.Name}[*].";
                    GetAssemblyProperties(pi.PropertyType.GetElementType(), list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                    path = JustifyPath(path);
                }
                else if (pi.PropertyType.IsNonStringClass())
                {
                    if (IsMaxCircularRefReached(list, parentId.Value, pi.PropertyType.Name))
                        continue;

                    AddToList(list, path, parentName, pi.Name, "object", parentId, id++, isFirst, "object", null, pi.PropertyType.Name, false);

                    temp = parentName;
                    parentName = pi.Name;
                    path += $"{pi.Name}.";
                    GetAssemblyProperties(pi.PropertyType, list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                    path = JustifyPath(path);
                }
                else if (pi.PropertyType.IsEnum)
                {
                    var enums = Enum.GetNames(pi.PropertyType);
                    AddToList(list, parentName, parentName, pi.Name, "enum", parentId, id++, isFirst, "enum", enums, pi.PropertyType.Name, false);
                }
                else
                {
                    var type = !pi.PropertyType.Name.Contains("List") ? pi.PropertyType.Name : $"[{pi.PropertyType.GetGenericArguments()[0]?.Name}]";
                    var mainType = ConvertType(pi.PropertyType, type);
                    AddToList(list, path, parentName, pi.Name, mainType.Type, parentId, id++, isFirst, mainType.Type, null, pi.PropertyType.Name, mainType.Nullable);
                }
            }
            return list;
        }

        private static string JustifyPath(string path)
        {
            path = path.Remove(path.Length - 1, 1);
            var pathlist = path.Split('.');
            for (int i = 0; i < pathlist.Length - 1; i++)
            {
                path = string.Concat(pathlist[i], ".");
            }
            return path;
        }
        public static IEnumerable<SwaggerAssemblyBasicInfoModel> GetAssemblyRootProperties(Type obj, List<SwaggerAssemblyBasicInfoModel> list, ref int id, string[] enums, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true, string parentType = "", bool nullable = false)
        {
            var properties = obj.GetProperties();
            foreach (var pi in properties)
                AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst, parentType, enums, pi.PropertyType.Name, nullable);

            return list;
        }

        public static IEnumerable<SwaggerAssemblyBasicInfoModel> GetAssemblyRootValueTypeProperties(Type obj, List<SwaggerAssemblyBasicInfoModel> list, ref int id, string[] enums, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true, string parentType = "", bool nullable = false)
        {
            var properties = obj.GetProperties();
            foreach (var pi in properties)
            {
                if (!pi.PropertyType.IsNonStringGenericEnumerable() &&
                   !pi.PropertyType.IsNonStringArrayRefType() &&
                   !pi.PropertyType.IsNonStringClass())
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst, parentType, enums, pi.PropertyType.Name, nullable);
            }
            return list;
        }

        public static List<SwaggerAssemblyBasicInfoModel> AddToList(List<SwaggerAssemblyBasicInfoModel> list, string path, string parentName, string name, string typeKind, int? parentId, int id, bool isFirst, string parentType, string[] enums, string typeName, bool nullable)
        {
            list.Add(new SwaggerAssemblyBasicInfoModel
            {
                ParentName = isFirst ? "Root" : parentName?.TrimEnd('>'),
                Path = $"{(!string.IsNullOrEmpty(path) ? $"{path}" : "")}{name}".ToLower(),
                ParentId = parentId,
                FullName = $"{name}:{typeKind}",
                Name = name,
                Type = typeKind.ToLower(),
                Id = id,
                ParentType = parentType,
                EnumValues = enums,
                TypeName = typeName,
                Nullable = nullable
            });
            return list;
        }

        public static (string Type, bool Nullable) ConvertType(Type type, string nameType)
        {
            (string Type, bool Nullable) result = (nameType, false);

            if (type == typeof(Nullable<Int32>))
            {
                result.Type = "int32";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<long>))
            {
                result.Type = "int64";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<bool>))
            {
                result.Type = "bool";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<decimal>))
            {
                result.Type = "decimal";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<double>))
            {
                result.Type = "double";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<Guid>))
            {
                result.Type = "guid";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<float>))
            {
                result.Type = "float";
                result.Nullable = true;
            }
            else if (type == typeof(Nullable<DateTime>))
            {
                result.Type = "datetime";
                result.Nullable = true;
            }

            return result;
        }
    }
}

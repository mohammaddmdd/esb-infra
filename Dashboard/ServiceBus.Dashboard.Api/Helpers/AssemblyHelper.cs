using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Api.SharedModel.Models;

namespace ServiceBus.Dashboard.Api.Helpers
{
    public static class AssemblyHelper
    {
        private static bool IsMaxCircularRefReached(List<AssemblyBasicInfoModel> list, int parentId, string typeName)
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

        public static IEnumerable<AssemblyBasicInfoModel> GetAssemblyProperties(Type obj, List<AssemblyBasicInfoModel> list, ref int id, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true)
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
                    AddToList(list, path, parentName, pi.Name, $"List:{pi.PropertyType.GetGenericArguments()[0]?.Name}", parentId, id++, isFirst, pi.PropertyType.GetGenericArguments()[0].Name);

                    if (IsMaxCircularRefReached(list, parentId.Value, pi.PropertyType.GetGenericArguments()[0].Name))
                        continue;

                    temp = parentName;
                    parentName += $"{pi.Name}>";
                    path += $"{pi.Name}[*].";
                    GetAssemblyProperties(pi.PropertyType.GetGenericArguments()[0], list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                    path = JustifyPath(path);
                }
                else if (pi.PropertyType.IsNonStringArrayRefType())
                {
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst, pi.PropertyType.GetElementType().Name);

                    if (IsMaxCircularRefReached(list, parentId.Value, pi.PropertyType.GetElementType().Name))
                        continue;

                    temp = parentName;
                    parentName += $"{pi.Name}>";
                    path += $"{pi.Name}[*].";
                    GetAssemblyProperties(pi.PropertyType.GetElementType(), list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                    path = JustifyPath(path);
                }
                else if (pi.PropertyType.IsNonStringClass())
                {
                    if (IsMaxCircularRefReached(list, parentId.Value, pi.PropertyType.Name))
                        continue;

                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst, pi.PropertyType.Name);
                    temp = parentName;
                    parentName += $"{pi.Name}>";
                    path += $"{pi.Name}.";
                    GetAssemblyProperties(pi.PropertyType, list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                    path = JustifyPath(path);
                }
                else
                {
                    AddToList(list, path, parentName, pi.Name, !pi.PropertyType.Name.Contains("List") ? pi.PropertyType.Name : $"List:{pi.PropertyType.GetGenericArguments()[0]?.Name}", parentId, id++, isFirst, pi.PropertyType.Name);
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
        public static IEnumerable<AssemblyBasicInfoModel> GetAssemblyRootProperties(Type obj, List<AssemblyBasicInfoModel> list, ref int id, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true)
        {
            var properties = obj.GetProperties();
            foreach (var pi in properties)
                AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst, pi.PropertyType.Name);

            return list;
        }

        public static IEnumerable<AssemblyBasicInfoModel> GetAssemblyRootValueTypeProperties(Type obj, List<AssemblyBasicInfoModel> list, ref int id, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true)
        {
            var properties = obj.GetProperties();
            foreach (var pi in properties)
            {
                if (!pi.PropertyType.IsNonStringGenericEnumerable() &&
                   !pi.PropertyType.IsNonStringArrayRefType() &&
                   !pi.PropertyType.IsNonStringClass())
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst, pi.PropertyType.Name);
            }
            return list;
        }

        public static List<AssemblyBasicInfoModel> AddToList(List<AssemblyBasicInfoModel> list, string path, string parentName, string name, string typeKind, int? parentId, int id, bool isFirst, string typeName)
        {
            list.Add(new AssemblyBasicInfoModel
            {
                ParentName = isFirst ? "Root" : parentName?.TrimEnd('>'),
                Path = $"{(!string.IsNullOrEmpty(path) ? $"{path}" : "")}{name}".ToLower(),
                ParentId = parentId,
                FullName = $"{name}:{typeKind}",
                Name = name,
                Type = typeKind.ToLower(),
                Id = id,
                TypeName = typeName
            });
            return list;
        }

    }
}

using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReflectionRuleEngine
{
    public class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Address Address { get; set; }
    }

    public class Address
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public Education[] Educations { get; set; }
    }

    public class UserProfile
    {
        public string Mobile { get; set; }
        public string NationalId { get; set; }
        public List<Address> Addresses { get; set; }

    }

    public class Education
    {
        public string UnivercityName { get; set; }
        public int Grade { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public long[] MyLongs { get; set; }
        public UserProfile UserProfile { get; set; }
        public List<Order> Orders { get; set; }
    }

    class Result
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Type { get; set; }
        public int? ParentId { get; set; }
        public string ParentName { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            int counter = 1;
            var dic = new List<Result>();
            var a = GetAssemblyProperties(typeof(User), dic, ref counter);

            var j = JsonConvert.SerializeObject(a);
            Console.ReadKey();
        }


        public static IEnumerable<Result> GetAssemblyProperties(Type obj, List<Result> list, ref int id, int? parentId = 0, string path = "", string parentName = "", bool isFirst = true)
        {
            string temp;
            var properties = obj.GetProperties();
            foreach (var pi in properties)
            {
                if (isFirst)
                {
                    path = "";
                    parentId = null;
                }

                if (pi.PropertyType.IsNonStringGenericEnumerable())
                {
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst);
                    temp = parentName;
                    parentName += $"{pi.Name}>";
                    path += $"{pi.Name}[*].";
                    GetAssemblyProperties(pi.PropertyType.GetGenericArguments()[0], list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                }
                else if (pi.PropertyType.IsNonStringArrayRefType())
                {
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst);
                    temp = parentName;
                    parentName += $"{pi.Name}>";
                    path += $"{pi.Name}[*].";
                    GetAssemblyProperties(pi.PropertyType.GetElementType(), list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                }
                else if (pi.PropertyType.IsNonStringClass())
                {
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst);
                    temp = parentName;
                    parentName += $"{pi.Name}>";
                    path += $"{pi.Name}.";
                    GetAssemblyProperties(pi.PropertyType, list, ref id, id - 1, path, parentName, false);
                    parentName = temp;
                }
                else
                {
                    AddToList(list, path, parentName, pi.Name, pi.PropertyType.Name, parentId, id++, isFirst);
                }
            }
            return list;
        }

        public static List<Result> AddToList(List<Result> list, string path, string parentName, string name, string typeName, int? parentId, int id, bool isFirst)
        {
            list.Add(new Result
            {
                ParentName = isFirst ? "Root" : parentName?.TrimEnd('>'),
                Path = $"{(!string.IsNullOrEmpty(path) ? $"{path}" : "")}{name}".ToLower(),
                ParentId = parentId,
                FullName = $"{name}:{typeName}",
                Name = name,
                Type = typeName.ToLower(),
                Id = id
            });
            return list;
        }
    }

    public static class Helper
    {
        public static bool IsNonStringClass(this Type type)
        {
            if (type.IsString() || !type.IsClass || type.IsArray || type.IsGenericType)
                return false;
            return true;
        }
        public static bool IsString(this Type type)
        {
            if (type == null || type != typeof(string))
                return false;
            return true;
        }
        public static bool IsNonStringGenericEnumerable(this Type type)
        {
            if (type.IsString() || !type.IsGenericType || type.GetGenericTypeDefinition() != typeof(List<>))
                return false;
            return typeof(IEnumerable).IsAssignableFrom(type);
        }
        public static bool IsNonStringArrayRefType(this Type type)
        {
            if (type.IsString() || !type.IsArray || type.GetElementType().IsValueType)
                return false;
            return true;
        }

    }
}

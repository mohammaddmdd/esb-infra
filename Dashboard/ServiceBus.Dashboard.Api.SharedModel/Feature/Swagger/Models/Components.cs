using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Api.SharedModel.Models
{
    public class Components
    {
        [JsonProperty("schemas")]
        public Dictionary<string, object> Schemas { get; set; }

        public static Dictionary<string, object> Set(string key, List<SwaggerAssemblyBasicInfoModel> list)
        {
            var res = new Dictionary<string, object>();
            res.Add(key, ComponentsSchemas.Set("object", list, 0));
            return res;
        }
    }

    public class ComponentsSchemas
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("properties")]
        public Dictionary<string, object> Properties { get; set; }

        public static ComponentsSchemas Set(string objName, List<SwaggerAssemblyBasicInfoModel> list, int parentId = 0)
        {
            var res = new ComponentsSchemas();
            res.Type = objName;
            res.Properties = SetProp(list, parentId);
            return res;
        }
        public static Dictionary<string, object> SetProp(List<SwaggerAssemblyBasicInfoModel> list, int parentId)
        {
            var res = new Dictionary<string, object>();
            foreach (var item in list.Where(s => s.ParentId == parentId))
            {
                if (item.ParentType != "object" && item.ParentId == parentId)
                {
                    res.Add(item.Name, ComponentsSchemasItem.Set(item));
                }
                else if (item.ParentType == "object")
                {
                    //if (item.Type == "object")
                    //    res.Add(item.Name, Set(item.ParentType, list.Where(s => s.ParentName != "Root" && s.ParentId >= item.Id).ToList(), item.Name));
                    //else if (item.Type == "array")
                    //    res.Add(item.Name, ComponentsSchemasArray.Set(item.ParentType, list.Where(s => s.ParentName != "Root" && s.ParentId >= item.Id).ToList(), item.Name));

                    if (item.Type == "object")
                        res.Add(item.Name, Set(item.ParentType, list, item.Id));
                    else if (item.Type == "array")
                        res.Add(item.Name, ComponentsSchemasArray.Set(item.ParentType, list, item.Id));
                }
            }
            return res;
        }
    }

    public class ComponentsSchemasArray
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("items")]
        public object Items { get; set; }

        public static ComponentsSchemasArray Set(string objName, List<SwaggerAssemblyBasicInfoModel> list, int parentId)
        {
            var res = new ComponentsSchemasArray();
            res.Type = "array";
            res.Items = ComponentsSchemas.Set(objName, list, parentId);
            return res;
        }
    }

    public class ComponentsSchemasItem
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("format")]
        public string Format { get; set; }
        [JsonProperty("enum")]
        public string[] Enum { get; set; }
        [JsonProperty("nullable")]
        public bool Nullable { get; set; }
        [JsonProperty("items")]
        public ItemsArray Items { get; set; }
        public static ComponentsSchemasItem Set(SwaggerAssemblyBasicInfoModel models)
        {
            var item = new ComponentsSchemasItem();

            switch (models.Type)
            {
                case "char":
                case "string":
                    item.Type = "string";
                    item.Format = "";
                    break;
                case "int":
                case "int32":
                case "byte":
                    item.Type = "integer";
                    item.Format = "int32";
                    item.Nullable = models.Nullable;
                    break;
                case "bool":
                case "boolean":
                    item.Type = "boolean";
                    item.Format = "";
                    item.Nullable = models.Nullable;
                    break;
                case "int64":
                case "long":
                    item.Type = "integer";
                    item.Format = "int64";
                    item.Nullable = models.Nullable;
                    break;
                case "guid":
                    item.Type = "string";
                    item.Format = "uuid";
                    item.Nullable = models.Nullable;
                    break;
                case "datetime":
                    item.Type = "string";
                    item.Format = "date-time";
                    item.Nullable = models.Nullable;
                    break;
                case "float":
                case "single":
                    item.Type = "number";
                    item.Format = "float";
                    item.Nullable = models.Nullable;
                    break;
                case "decimal":
                case "double":
                    item.Type = "number";
                    item.Format = "double";
                    item.Nullable = models.Nullable;
                    break;
                case "enum":
                    item.Type = "integer";
                    item.Enum = models.EnumValues;
                    break;
                default:
                    if (models.Type.Contains('[') && models.Type.Contains(']'))
                    {
                        item.Type = "array";
                        item.Items = ItemsArray.Set(models.Type.Replace("[", string.Empty).Replace("]", string.Empty));
                        item.Nullable = models.Nullable;
                    }
                    else
                    {
                        item.Type = models.Type;
                        item.Format = "";
                        item.Nullable = models.Nullable;
                    }
                    break;
            }

            return item;
        }
    }

    public class ItemsArray
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("format")]
        public string Format { get; set; }
        public static ItemsArray Set(string type)
        {
            var item = new ItemsArray();

            switch (type)
            {
                case "char":
                case "string":
                    item.Type = "string";
                    item.Format = "";
                    break;
                case "int":
                case "int32":
                case "byte":
                    item.Type = "integer";
                    item.Format = "int32";
                    break;
                case "int64":
                case "long":
                    item.Type = "integer";
                    item.Format = "int64";
                    break;
                case "float":
                case "single":
                    item.Type = "number";
                    item.Format = "float";
                    break;
                case "decimal":
                case "double":
                    item.Type = "number";
                    item.Format = "double";
                    break;
                default:
                    item.Type = type;
                    item.Format = "";
                    break;
            }

            return item;
        }
    }
}
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Api.SharedModel.Models
{
    // Paths
    public class Paths
    {
        [JsonProperty("tags")]
        public string[] Tags { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        //[JsonProperty("summery")]
        //public string Summery { get; set; }
        [JsonProperty("operationId")]
        public string OperationId { get; set; }
        [JsonProperty("parameters")]
        public List<SwaggerParameter> Parameters { get; set; }
        [JsonProperty("requestBody")]
        public RequestContent RequestBody { get; set; }
        [JsonProperty("responses")]
        public Dictionary<string, Response> Responses { get; set; } = new Dictionary<string, Response>();
        [JsonProperty("deprecated")]
        public bool Deprecated { get; set; }
        public static Paths Set(ModuleApiSwaggerModels moduleApi, List<SwaggerParameter> parameters)
        {
            var paths = new Paths();
            paths.Tags = new string[] { moduleApi.ModuleName };
            paths.OperationId = moduleApi.OperationId;
            paths.Parameters = parameters; //Parameter.Set();

            if (moduleApi.ModuleApiInputOutpuTypes.Any(s => !s.IsOutput && s.BankName == "dotin"))
            {
                string input = $"{moduleApi.ModuleName}-{moduleApi.ApiUrl.Replace("/", string.Empty).Replace("//", string.Empty)}-Input";
                string type = string.Empty;
                if (moduleApi.RunningStrategy == 0)
                    type = "object";
                else if (moduleApi.RunningStrategy == 1 || moduleApi.RunningStrategy == 2)
                    type = "array";
                paths.RequestBody = RequestContent.Set("application/json", input, moduleApi.ModuleApiInputOutpuTypes.FirstOrDefault(s => !s.IsOutput).Description, type);
            }
            if (moduleApi.ModuleApiInputOutpuTypes.Any(s => s.IsOutput && s.BankName == "dotin"))
            {
                string output = $"{moduleApi.ModuleName}-{moduleApi.ApiUrl.Replace("/", string.Empty).Replace("//", string.Empty)}-Output";
                paths.Responses = new Dictionary<string, Response>() { { "200", Response.Set("application/json", output, moduleApi.ModuleApiInputOutpuTypes.FirstOrDefault(s => s.IsOutput).Description) } };
            }

            paths.Deprecated = !moduleApi.IsActive;
            paths.Description = moduleApi.Description;
            //paths.Summery = moduleApi.ApiName;

            if (moduleApi.RunningStrategy == 2)
            {
                parameters.Add(SwaggerParameter.Set("AsyncRequest", "header", "boolean"));
                parameters.Add(SwaggerParameter.Set("AsyncCallBackUrl", "header", "string"));
                parameters.Add(SwaggerParameter.Set("AsyncTrackerId", "header", "string"));
            }

            return paths;
        }
    }

    public class SwaggerParameter
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("in")]
        public string In { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("schema")]
        public ParameterSchema Schema { get; set; }
        [JsonProperty("required")]
        public bool Required { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        public static SwaggerParameter Set(string name, string @in, string type, string description = "", bool required = false)
        {
            var parameter = new SwaggerParameter();
            parameter.Name = name;
            parameter.In = @in;
            parameter.Required = required;
            parameter.Description = description;
            if (type == "boolean" || type == "file")
                parameter.Schema = ParameterSchema.Set(type);
            else
                parameter.Type = type;

            return parameter;
        }
    }

    public class Response
    {
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("content")]
        public Dictionary<string, ResponeContent> Content { get; set; } = new Dictionary<string, ResponeContent>();
        public static Response Set(string key, string address, string description)
        {
            var res = new Response();
            res.Description = description;
            res.Content.Add(key, ResponeContent.Set("object", address));
            return res;
        }

    }

    public class ResponeContent
    {
        [JsonProperty("schema")]
        public object Schema { get; set; }

        public static ResponeContent Set(string type, string address)
        {
            var res = new ResponeContent();

            if (type == "array")
                res.Schema = ResponseSchema.Set(type, address);
            else if (type == "object")
                res.Schema = Items.Set(address);

            return res;
        }
    }

    public class ResponseSchema
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("items")]
        public Items Items { get; set; }

        public static ResponseSchema Set(string type, string address)
        {
            var res = new ResponseSchema();
            res.Type = type;
            res.Items = Items.Set(address);
            return res;
        }
    }

    public class RequestContent
    {
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("content")]
        public Dictionary<string, ResponeContent> Content { get; set; } = new Dictionary<string, ResponeContent>();

        public static RequestContent Set(string key, string address, string description, string type)
        {
            var res = new RequestContent();
            res.Description = description;
            res.Content.Add(key, ResponeContent.Set(type, address));
            //res.Content.Add(key, RequestSchema.Set(type, address));

            return res;
        }
    }

    public class RequestSchema
    {
        [JsonProperty("schema")]
        public Items Items { get; set; }
        public static RequestSchema Set(string address)
        {
            var res = new RequestSchema();
            res.Items = Items.Set(address);
            return res;
        }

    }

    public class Items
    {
        [JsonProperty("$ref")]
        public string Ref { get; set; }
        public static Items Set(string address)
        {
            var res = new Items();
            res.Ref = $"#/components/schemas/{address}";
            return res;
        }
    }

    public class ParameterSchema
    {
        [JsonProperty("type")]
        public object type { get; set; }

        public static ParameterSchema Set(object type)
        {
            var res = new ParameterSchema();
            res.type = type;

            return res;
        }
    }
}

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class JsonUtil : IJsonUtil
    {
        public string ToJson(object value)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            return JsonConvert.SerializeObject(value, Formatting.Indented, settings);
        }

        public object Deserialize(string value)
        {
            return Deserialize<object>(value);
        }

        public T Deserialize<T>(string value)
        {
            return JsonConvert.DeserializeObject<T>(value);
        }
    }
}

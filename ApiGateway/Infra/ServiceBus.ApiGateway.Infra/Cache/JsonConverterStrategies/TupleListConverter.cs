using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ServiceBus.ApiGateway.Infra.Cache.JsonConverterStrategies;

public class TupleListConverter : JsonConverter<List<(string Key, string Value)>>
{
    public override void WriteJson(JsonWriter writer, List<(string, string)> value, JsonSerializer serializer)
    {
        writer.WriteStartArray();
        foreach (var (key, val) in value)
        {
            writer.WriteStartObject();
            writer.WritePropertyName(key);
            writer.WriteValue(val);
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    }

    public override List<(string, string)> ReadJson(JsonReader reader, Type objectType,
        List<(string, string)> existingValue,
        bool hasExistingValue, JsonSerializer serializer)
    {
        var result = new List<(string, string)>();
        var array = JArray.Load(reader);

        foreach (var item in array)
        {
            var jobj = (JObject)item;
            var prop = jobj.Properties().First();

            result.Add((prop.Name, prop.Value.ToString()));
        }

        return result;
    }
}
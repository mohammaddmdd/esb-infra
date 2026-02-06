using Newtonsoft.Json;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public class CustomGuidConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            //return objectType == typeof(Guid);
            return objectType == typeof(string);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            //if (objectType != typeof(Guid))
            if (objectType != typeof(string))
            {
                throw CreateException($"Expected GUID value, but found {reader.TokenType}.", reader);
            }
            return Guid.TryParse(reader.Value.ToString(), out var _guid) ? _guid : Guid.NewGuid();
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }

        private static Exception CreateException(string message, JsonReader reader)
        {
            var info = (IJsonLineInfo)reader;
            return new JsonSerializationException(
                $"{message} Path '{reader.Path}', line {info.LineNumber}, position {info.LinePosition}.");
        }
    }
}

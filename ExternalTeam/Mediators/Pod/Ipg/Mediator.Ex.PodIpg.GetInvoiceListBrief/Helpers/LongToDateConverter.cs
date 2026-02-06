using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Extentions;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers
{
    public class LongToDateConverter : JsonConverter
    {

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken jToken = JValue.ReadFrom(reader);

            return jToken.Value<long?>();
        }

        public override bool CanConvert(Type objectType)
        {
            return typeof(System.Int64).Equals(objectType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, ((long?)value).ToSafeStringDateTimeWithoutDefault());
        }
    }
}

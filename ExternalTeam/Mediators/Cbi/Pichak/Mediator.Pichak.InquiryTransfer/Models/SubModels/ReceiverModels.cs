using Newtonsoft.Json;

namespace Mediator.Pichak.InquiryTransfer.Models
{
    public class ResponseReceiver
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }
    }

    public class ResultReceiver
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static ResultReceiver Set(ResponseReceiver receiver)
        {
            if (receiver == null)
                return null;

            return new ResultReceiver
            {
                Name = receiver.Name,
                IdCode = receiver.IdCode,
                IdType = receiver.IdType,
                ShahabId = receiver.ShahabId
            };
        }
    }
}

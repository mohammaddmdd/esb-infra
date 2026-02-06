using Newtonsoft.Json;

namespace Mediator.Pichak.InquiryTransfer.Models
{
    public class ResponseHolder
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        [JsonProperty("acceptTransfer")]
        public int AcceptTransfer { get; set; }

        [JsonProperty("lastActionDate")]
        public string LastActionDate { get; set; }
    }

    public class ResultHolder
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public int AcceptTransfer { get; set; }
        public string LastActionDate { get; set; }

        internal static ResultHolder Set(ResponseHolder holder)
        {
            if (holder == null)
                return null;

            return new ResultHolder
            {
                Name = holder.Name,
                IdCode = holder.IdCode,
                IdType = holder.IdType,
                AcceptTransfer = holder.AcceptTransfer,
                LastActionDate = holder.LastActionDate
            };
        }
    }
}

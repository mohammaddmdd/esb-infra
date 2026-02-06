using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Pichak.OwnerChequeStatus.Models
{
    public class OutputRequest
    {
        [Description("کد شناسایی مشتری")]
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty("idType")]
        public int IdType { get; set; }

        [Description("شناسه صیاد چک")]
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType,
                SayadId = inputRequest.SayadId
            };
        }
    }
}
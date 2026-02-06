using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Pichak.TransfersChain.Models
{
    public class OutputRequest
    {
        [Description("شناسه صیاد چک")]
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [Description("نوع چک")]
        [JsonProperty("chequeType")]
        public string ChequeType { get; set; }

        [Description("کد شناسایی یکی از افراد در زنجیره ذینفعان چک")]
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                SayadId = inputRequest.SayadId,
                ChequeType = inputRequest.ChequeType.ToString(),
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType
            };
        }
    }
}

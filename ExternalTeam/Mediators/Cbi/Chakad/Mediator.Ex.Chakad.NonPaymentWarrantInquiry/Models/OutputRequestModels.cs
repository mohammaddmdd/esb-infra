using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        [JsonProperty("chequeType")]
        public string ChequeType { get; set; }

        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        public static OutputRequest Create(InputRquest inputRquest)
        {
            if (inputRquest is null)
                return null;

            return new OutputRequest 
            { 
                IdCode = inputRquest.IdCode,
                IdType = inputRquest.IdType,
                SayadId = inputRquest.SayadId,
                ChequeType = inputRquest.ChequeType,
            };
        }
    }
}

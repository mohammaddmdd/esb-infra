using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شناسه صیاد چک 
        /// </summary>
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        /// <summary>
        /// کد شناسایی دارنده چک
        /// </summary>
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        /// <summary>
        /// نوع کد شناسایی
        /// </summary>
        [JsonProperty("idType")]
        public int IdType { get; set; }

        /// <summary>
        /// نوع چک
        /// </summary>
        [JsonProperty("chequeType")]
        public int ChequeType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                SayadId = inputRequest.SayadId,     
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType,
                ChequeType = inputRequest.ChequeType
            };
        }
    }
}

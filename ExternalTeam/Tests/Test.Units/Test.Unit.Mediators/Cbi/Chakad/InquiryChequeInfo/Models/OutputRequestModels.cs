using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models
{
    public class OutputRequestTest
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

        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                SayadId = inputRequest.SayadId,
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType,
                ChequeType = inputRequest.ChequeType
            };
        }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه صیاد چک 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        /// <summary>
        /// کد شناسایی دارنده چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        /// <summary>
        /// نوع کد شناسایی
        /// </summary>
        [JsonProperty(Required = Required.Always)]        
        public int IdType { get; set; }

        /// <summary>
        /// نوع چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int ChequeType { get; set; }
    }
}

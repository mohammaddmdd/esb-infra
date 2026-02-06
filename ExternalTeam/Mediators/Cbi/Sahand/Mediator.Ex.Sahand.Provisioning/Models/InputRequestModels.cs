using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sahand.Provisioning.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:8)=>1114")]
        public string Trace { get; set; }

        /// <summary>
        /// شناسه دنا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(11:11)=>1114")]
        public string TokenRequestorId { get; set; }

        /// <summary>
        /// شناسه یکتا 
        /// </summary>
        //[JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1114")]
        public string PanUniqueReference { get; set; }

        public int? TermsAndConditionsAcceptance { get; set; }

        /// <summary>
        /// CVV2مندرج در پشت یا رو کارت 
        /// </summary>
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EncCvv2 { get; set; }
                
        public string PaymentAppInstanceId { get; set; }

        public string EncTokenUniqueReference { get; set; }
    }
}

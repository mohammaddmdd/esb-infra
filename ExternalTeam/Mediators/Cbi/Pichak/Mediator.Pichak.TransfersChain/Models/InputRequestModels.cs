using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Pichak.TransfersChain.Models
{
    public class InputRequest
    {
        [Description("شناسه صیاد چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [Description("نوع چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int ChequeType { get; set; }

        [Description("کد شناسایی یکی از افراد در زنجیره ذینفعان چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }             
    }
}

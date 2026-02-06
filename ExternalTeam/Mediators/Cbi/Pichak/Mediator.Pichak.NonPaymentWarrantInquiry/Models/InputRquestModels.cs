using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Pichak.NonPaymentWarrantInquiry.Models
{
    public interface IRequestBody { }
    public class InputRquest : IRequestBody
    {
        [Description("کد شناسایی مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }

        [Description("نوع چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(1:1)=>1114")]
        public string ChequeType { get; set; }

        [Description("شناسه صیاد چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }
    }
}

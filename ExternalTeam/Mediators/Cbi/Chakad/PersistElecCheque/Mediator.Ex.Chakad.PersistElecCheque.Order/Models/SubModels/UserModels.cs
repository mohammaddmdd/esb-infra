using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputUser
    {
        [Description("نام مالک حساب عهده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Name { get; set; }

        [Description("کد شناسایی مالک حساب عهده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
}

using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputChequeSigner
    {
        [Description("اطلاعات مشتری امضاکننده حقیقی")]
        [JsonProperty(Required = Required.Always)]
        public InputRealSigner Signer { get; set; }

        [Description("اطلاعات مشتری مجوز دهنده برای امضاء")]
        public InputSignGrantor SignGrantor { get; set; }

        [Description("مهر حقوقی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9)=>1194")]
        public int LegalStamp { get; set; }
    }
}

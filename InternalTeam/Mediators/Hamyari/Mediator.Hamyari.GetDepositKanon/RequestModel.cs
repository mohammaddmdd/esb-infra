using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Hamyari.GetDepositKanon
{
    public class RequestModel
    {
        public string CustomerNumber { get; set; }

        public string BankerCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;WhiteList(InternetBankPanel,EsbCustomerMobileBank,EsbCustomerPishkhan)")]
        public string PanelType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941,مقداری برای پارامتر ورودی اجباری ارسال نشده است")]
        public string DepositNumber { get; set; }
    }
}

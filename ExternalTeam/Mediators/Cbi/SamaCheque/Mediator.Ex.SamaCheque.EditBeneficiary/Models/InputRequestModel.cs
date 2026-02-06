using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.EditBeneficiary.Models
{
    public class InputRequest
    {
        [Description("اطلاعات اصلاح مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public Customer Customer { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }

    public class Customer
    {
        [Description("جنسيت")]
        [JsonProperty(Required = Required.Always)]
        public int Gender { get; set; }

        [Description("كد رهگيري")]
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }

        [Description("كد ملي")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalId { get; set; }

        [Description("نوع شخص")]
        [JsonProperty(Required = Required.Always)]
        public int PersonType { get; set; }

        [Description("كد شهاب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShahabId { get; set; }
    }
}

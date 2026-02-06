using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Cms.ChangeCardPinValidation
{
    public class Request
    {
        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardNumber { get; set; }
        public PinTypeEnum PinType { get; set; }
        public PinValidationTypeEnum PinValidationType { get; set; }

    }

    public enum PinTypeEnum
    {
        Pin1 = 1,
        Pin2 = 2,
        Pin1AndPin2 =3
    }

    public enum PinValidationTypeEnum
    {
        Static = 1,
        Dynamic = 2,
        DynamicAndStatic = 3,
    }

}

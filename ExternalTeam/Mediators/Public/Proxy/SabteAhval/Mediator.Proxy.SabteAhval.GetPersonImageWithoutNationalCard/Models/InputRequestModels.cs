using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]        
        public string NationalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ShenasnamehSeri { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ShenasnamehSerial { get; set; }

        public void Validate()
        {
            if (NationalId.Contains('-') || NationalId.Contains(' ') || NationalId.Length < 10 || NationalId.Length >= 11 || ShenasnamehSerial.Length > 6)
                throw new MediatorException("اطلاعات ورودی اشتباه است.", 1038);
        }        
    }
}

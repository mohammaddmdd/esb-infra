using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.IpgApi.GetCardInformation.Models
{
    public class InputRequest
    {
        public string DestinationCardNumber { get; set; }

        public string ClientUserAgent { get; set; }

        public string ClientDeviceId { get; set; }

        public string ClientPlatform { get; set; }

        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ClientMobileNumber { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string SourceCardNumber { get; set; }

        public string Pin2 { get; set; }

        public string Cvv2 { get; set; }

        public string ExpireMonth { get; set; }

        public string ExpireYear { get; set; }

        public int Amount { get; set; }

        public int Terminal { get; set; }

        public string AppName { get; set; }

        public string ClientEmail { get; set; }

        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientIP { get; set; }

        public ulong LoadCard { get; set; }

        public string TransactionId { get; set; }
    }
}

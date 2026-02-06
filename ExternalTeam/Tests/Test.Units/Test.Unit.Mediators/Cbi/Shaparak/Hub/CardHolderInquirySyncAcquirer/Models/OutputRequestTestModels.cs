using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Shared;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("sourcePAN")]
        public string SourcePAN { get; set; }

        [JsonProperty("destinationPAN")]
        public string DestinationPAN { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("sourceAddress")]
        public string SourceAddress { get; set; }

        [JsonProperty("localization")]
        public LanguageEnum Localization { get; set; }

        [JsonProperty("acceptorCode")]
        public string AcceptorCode { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("terminalType")]
        public ShaparakTerminalType TerminalType { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestTest
            {
                TrackingNumber = inputRequest.TransactionId,
                SourcePAN = inputRequest.CardId,
                DestinationPAN = inputRequest.DestinationPAN,
                Amount = inputRequest.Amount,
                ReferenceNumber = inputRequest.SpecialNumber,
                SourceAddress = inputRequest.SourceAddress,
                Localization = inputRequest.Localization.GetValueOrDefault(),
                AcceptorCode = inputRequest.AcceptorCode,
                TerminalNumber = inputRequest.TerminalNumber,
                TerminalType = ShaparakTerminalMapping.GetValue(inputRequest.TerminalType.GetValueOrDefault())
            };
        }

        private static readonly Dictionary<ReqTerminalType, ShaparakTerminalType> ShaparakTerminalMapping = new Dictionary<ReqTerminalType, ShaparakTerminalType>()
        {
            {ReqTerminalType.Unknown ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.Internet ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.Kiosk ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.Mobile,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.Internal,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.PayPal,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.MobileWAP ,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.Pos ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.PinPad ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.ATM ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.USSD,ShaparakTerminalType.ExposedAPI},
            {ReqTerminalType.InternetBank ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.EpayPayPal,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.MobileSMS,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.MobileBank,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.PayPalSMS,ShaparakTerminalType.ExposedAPI},
            {ReqTerminalType.PayPalUSSD,ShaparakTerminalType.ExposedAPI},
            {ReqTerminalType.PayPalTV,ShaparakTerminalType.ExposedAPI},
            {ReqTerminalType.KioskCard ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.MobileBankSMS,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.MobileBankGPRS,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.MobileGPRS,ShaparakTerminalType.MOBILE},
            {ReqTerminalType.PayPalTelephone ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.Finix ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.ESB ,ShaparakTerminalType.INTERNET},
            {ReqTerminalType.Pod ,ShaparakTerminalType.INTERNET}
        };
    }
}

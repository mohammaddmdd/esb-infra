using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ipg.TransferCardToIban
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long ReferenceNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int MerchantCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int TerminalCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string CardNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Pin2 { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Cvv2 { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ExpireMonth { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ExpireYear { get; set; }
        public string ClientIP { get; set; }
        public string EMail { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Terminal { get; set; }
        public string Appname { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Iban { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }
    }

    public enum ModernTerminal
    {
        Unknown = 0,
        Internet = 1,
        Kiosk = 2,
        Mobile = 3,
        Telephone = 4,
        Internal = 5,
        PayPal = 6,
        MobileWAP = 7,
        Pos = 8,
        PinPad = 9,
        ATM = 10,
        USSD = 11,
        InternetBank = 12,
        EpayPayPal = 13,
        MobileSMS = 14,
        MobileBank = 15,
        PayPalSMS = 16,
        PayPalUSSD = 17,
        PayPalTV = 18,
        KioskCard = 19,
        MobileBankSMS = 20,
        MobileBankGPRS = 21,
        MobileGPRS = 22,
        PayPalTelephone = 23,
        Finix = 24,
        ESB = 25,
        Pod = 26,
        PayMakers = 27
    }

}

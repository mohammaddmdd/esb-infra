using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.IPG.GetCardInformation
{
    public class Request
    {
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره کارت مبدا")]
        public string SourceCardNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شناسه کارت مقصد")]
        public string DestinationCardNum { get; set; }
        public LanguageEnum Language { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public ModernTerminal Terminal { get; set; }
        public string AppName { get; set; }
        public string CardHolderMobileNo { get; set; }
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
        Finix = 24
    }
    public enum LanguageEnum
    {
        Unknown,
        Fa,
        En
    }

}

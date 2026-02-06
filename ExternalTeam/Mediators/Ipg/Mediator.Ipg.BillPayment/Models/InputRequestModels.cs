using Mediator.Ipg.BillPayment.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ipg.BillPayment.Models
{
    public class BillPaymentRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:16)=>1114")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:12)=>2319")]
        public string Pin2 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(3:4)=>1114")]
        public string Cvv2 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(2:2)=>1111")]
        public string ExpireMonth { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(2:2)=>1112")]
        public string ExpireYear { get; set; }

        public string Email { get; set; }

        public string ClientIP { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BillIdentificationArg { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentIdentificationArg { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int DestCommandID { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Terminal { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MerchantCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TerminalCode { get; set; }

        public string Mobile { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public string Track2 { get; set; }

        public string PinBlock { get; set; }

        public string AppName { get; set; }

        public bool IsUndefinedBill { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Enum.IsDefined(typeof(ModernTerminal), Terminal))
                errorList.Add(ExceptionHelper.GenerateError(2113, "Terminal", Terminal));

            if (!string.IsNullOrEmpty(Terminal) && !new[] { "mobile", "telephone", "ussd" }.Contains(Terminal.ToLower()))
            {
                if (string.IsNullOrWhiteSpace(Cvv2))
                    errorList.Add(ExceptionHelper.GenerateError(1110, "Cvv2"));

                if (string.IsNullOrWhiteSpace(ExpireMonth))
                    errorList.Add(ExceptionHelper.GenerateError(3064, "ExpireMonth"));

                if (string.IsNullOrWhiteSpace(ExpireYear))
                    errorList.Add(ExceptionHelper.GenerateError(3064, "ExpireYear"));

                if (IsUndefinedBill && Amount == default)
                    errorList.Add(ExceptionHelper.GenerateError(45, "Amount"));
            }

            if (errorList.Any())
                throw new MediatorException("input data is wrong", 1038, errorList);
        }
    }

    public enum ModernTerminal
    {
        Unknown,
        Internet,
        Kiosk,
        Mobile,
        Telephone,
        Internal,
        PayPal,
        MobileWAP,
        Pos,
        PinPad,
        ATM,
        USSD,
        InternetBank,
        EpayPayPal,
        MobileSMS,
        MobileBank,
        PayPalSMS,
        PayPalUSSD,
        PayPalTV,
        KioskCard,
        MobileBankSMS,
        MobileBankGPRS,
        MobileGPRS,
        PayPalTelephone,
        Finix,
        ESB,
        Pod,
        PayMakers

    }
}

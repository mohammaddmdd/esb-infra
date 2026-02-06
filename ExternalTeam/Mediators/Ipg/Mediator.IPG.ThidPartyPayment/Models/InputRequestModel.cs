using Mediator.IPG.ThidPartyPayment.Helpers;
using Mediator.IPG.ThidPartyPayment.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.IPG.ThidPartyPayment.Models
{

    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)=>1194")]
        public int MerchantCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public int TerminalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:12)=>2319")]
        public string Pin2 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(3:4)=>1114")]
        public string Cvv2 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(1::12)=>1111")]
        public int? ExpireMonth { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(0::99)=>1112")]
        public int? ExpireYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public decimal Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public int Company { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string TransactionDate { get; set; }

        public string Email { get; set; }

        public string ClientIP { get; set; }

        public string AppName { get; set; }

        public string CardHolderMobileNo { get; set; }

        public string MultiPaymentData { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Enum.IsDefined(typeof(ModernTerminal), Terminal))
                errorList.Add(ExceptionHelper.GenerateError((int)ResultCodeTypes.InvalidTerminalType, "Terminal", Terminal));
          
            if (Terminal != ModernTerminal.Mobile && Terminal != ModernTerminal.Telephone && Terminal != ModernTerminal.USSD)
            {
                if (string.IsNullOrWhiteSpace(Cvv2))
                    errorList.Add(ExceptionHelper.GenerateError((int)ResultCodeTypes.Cvv2IsEmpty, "Cvv2"));


                if (ExpireMonth == null)
                    errorList.Add(ExceptionHelper.GenerateError((int)ResultCodeTypes.RequiredParameterIsNotEntered, "ExpireMonth"));


                if (ExpireYear == null)
                    errorList.Add(ExceptionHelper.GenerateError((int)ResultCodeTypes.RequiredParameterIsNotEntered, "ExpireYear"));
            }

            if(errorList.Any())
                throw new MediatorException("input data is wrong", (int)ResultCodeTypes.WrongInputParameters, errorList);                          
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

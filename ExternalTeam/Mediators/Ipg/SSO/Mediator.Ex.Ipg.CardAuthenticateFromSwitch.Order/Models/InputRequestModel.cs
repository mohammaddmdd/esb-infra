using System;
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:16)=>3199")]
        public string CardNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(5:12)=>2319")]
        public string Pin2 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(3:4)=>1114")]
        public string Cvv2 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(1::12)=>1111")]
        public int? ExpireMonth { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(0::99)=>1417")]
        public int? ExpireYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }

        public string Track2 { get; set; }

        public string Pin1 { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (!Enum.IsDefined(typeof(ModernTerminal), Terminal))
                errorList.Add(new ErrorItemWithValue() { Code = 2113, ParamName = nameof(Terminal), ParamPath = nameof(Terminal), Values = new List<object> { Terminal } });

            if (!string.IsNullOrWhiteSpace(Track2))
            {
                if (string.IsNullOrWhiteSpace(Pin1))
                {
                    if (Pin1 is null)
                        errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = nameof(Pin1), ParamPath = nameof(Pin1), Values = new List<object> { Pin1 } });
                    else
                        errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = nameof(Pin1), ParamPath = nameof(Pin1), Values = new List<object> { Pin1 } });
                }
            }
            else
            {                
                if (string.IsNullOrWhiteSpace(Pin2))
                {
                    if (Pin2 is null)
                        errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = nameof(Pin2), ParamPath = nameof(Pin2), Values = new List<object> { Pin2 } });
                    else
                        errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = nameof(Pin2), ParamPath = nameof(Pin2), Values = new List<object> { Pin2 } });
                }

                if (string.IsNullOrWhiteSpace(Cvv2))
                {
                    if (Cvv2 is null)
                        errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = nameof(Cvv2), ParamPath = nameof(Cvv2), Values = new List<object> { Cvv2 } });
                    else
                        errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = nameof(Cvv2), ParamPath = nameof(Cvv2), Values = new List<object> { Cvv2 } });
                }

                if (ExpireMonth is null)
                    errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = nameof(ExpireMonth), ParamPath = nameof(ExpireMonth), Values = new List<object> { ExpireMonth } });

                if (ExpireYear is null)
                    errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = nameof(ExpireYear), ParamPath = nameof(ExpireYear), Values = new List<object> { ExpireYear } });
            }

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", 1038, errorList);
        }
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
        Esb = 25,
        Pod = 26,
        PayMakers = 27
    }
}

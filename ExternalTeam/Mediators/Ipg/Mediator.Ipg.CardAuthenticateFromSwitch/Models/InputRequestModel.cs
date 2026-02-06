using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ipg.CardAuthenticateFromSwitch.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public string CardNumber { get; set; }

        public string Pin2 { get; set; }

        public string Cvv2 { get; set; }

        public int? ExpireMonth { get; set; }

        public int? ExpireYear { get; set; }

        public string Email { get; set; }

        public string ClientIP { get; set; }

        public string LoadCard { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }

        public string AppName { get; set; }

        public string CardHolderMobileNo { get; set; }

        public string Track2 { get; set; }

        public string Pin1 { get; set; }

        public long? MerchantId { get; set; }

        public int? TerminalId { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (!string.IsNullOrWhiteSpace(Track2))
            {
                if (string.IsNullOrWhiteSpace(Pin1))
                    errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = nameof(Pin1), ParamPath = nameof(Pin1), Values = new List<object> { Pin1 } });
            }
            else
            {
                if (string.IsNullOrWhiteSpace(Pin2) || string.IsNullOrWhiteSpace(Cvv2) || ExpireMonth is null || ExpireYear is null)
                {                    
                    if (string.IsNullOrWhiteSpace(Pin2))
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = nameof(Pin2), ParamPath = nameof(Pin2) });
                    if (string.IsNullOrWhiteSpace(Cvv2))
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = nameof(Cvv2), ParamPath = nameof(Cvv2) });
                    if (ExpireMonth is null)
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = nameof(ExpireMonth), ParamPath = nameof(ExpireMonth) });
                    if (ExpireYear is null)
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = nameof(ExpireYear), ParamPath = nameof(ExpireYear) });
                }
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
        Finix = 24
    }
}

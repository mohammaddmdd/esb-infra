using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Shaparak
{
    public class CardInfoOutput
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
        public int? Localization { get; set; }

        [JsonProperty("acceptorCode")]
        public string AcceptorCode { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("terminalType")]
        public int? TerminalType { get; set; }

        public static CardInfoOutput Create(CardInfoInput cardInfoInput, OtpInput otpInputRequest)
        {
            return new CardInfoOutput
            {
                TrackingNumber=Guid.NewGuid().ToString().Replace("-",""),
                SourcePAN = otpInputRequest.CardId,
                DestinationPAN = string.IsNullOrEmpty(cardInfoInput.DestinationPAN) ? otpInputRequest.DestinationPAN : cardInfoInput.DestinationPAN,
                Amount = cardInfoInput.Amount == 0 ? otpInputRequest.Amount : cardInfoInput.Amount,
                ReferenceNumber = new Random().Next(100000,int.MaxValue).ToString(),
                SourceAddress = string.IsNullOrEmpty(cardInfoInput.SourceAddress) ? otpInputRequest.AccessAddress : cardInfoInput.SourceAddress,
                Localization = cardInfoInput.Localization.GetValueOrDefault(),
                AcceptorCode = string.IsNullOrEmpty(cardInfoInput.AcceptorCode) ? otpInputRequest.AcceptorCode : cardInfoInput.AcceptorCode,
                TerminalNumber = string.IsNullOrEmpty(cardInfoInput.TerminalNumber) ? otpInputRequest.TerminalNumber : cardInfoInput.TerminalNumber,
                TerminalType = cardInfoInput.TerminalType == null ? otpInputRequest.TerminalType.GetValueOrDefault() : cardInfoInput.TerminalType.GetValueOrDefault()
            };
        }
    }

    public class OtpOutput
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("sourcePAN")]
        public string SourcePAN { get; set; }

        [JsonProperty("destinationPAN")]
        public string DestinationPAN { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("transactionType")]
        public int TransactionType { get; set; }

        [JsonProperty("acceptorCode")]
        public string AcceptorCode { get; set; }

        [JsonProperty("acceptorName")]
        public string AcceptorName { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("terminalType")]
        public int? TerminalType { get; set; }

        [JsonProperty("approvalCode")]
        public string ApprovalCode { get; set; }

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("stan")]
        public int? Stan { get; set; }

        [JsonProperty("accessAddress")]
        public string AccessAddress { get; set; }

        [JsonProperty("securityType")]
        public int SecurityType { get; set; }

        [JsonProperty("securityFactor")]
        public string SecurityFactor { get; set; }

        [JsonProperty("iin")]
        public string Iin { get; set; }

        internal static OtpOutput Create(OtpInput inputRequest,string approval, int securityType)
        {
            if (inputRequest == null) return null;
            return new OtpOutput
            {
                TrackingNumber = Guid.NewGuid().ToString().Replace("-", ""),
                AcceptorCode = inputRequest.AcceptorCode,
                AcceptorName = inputRequest.AcceptorName,
                TerminalNumber = inputRequest.TerminalNumber,
                TerminalType = inputRequest.TerminalType,
                AccessAddress = inputRequest.AccessAddress,
                Amount = inputRequest.Amount,
                ApprovalCode = approval,
                DestinationPAN = inputRequest.DestinationPAN,
                Iin = inputRequest.Iin,
                Rrn = inputRequest.RefrenceNumber,               
                SecurityType = securityType,
                SourcePAN = inputRequest.CardId,
                Stan = inputRequest.SeqNumber,                
                TransactionType = inputRequest.TransactionType
            };
        }
    }

    public enum LanguageEnum
    {
        Fa = 0,
        En = 1
    }

    public enum ReqTerminalType
    {
        Unknown = 0,
        Internet = 1,
        Kiosk = 2,
        Mobile = 3,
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
        Pod = 26
    }
}
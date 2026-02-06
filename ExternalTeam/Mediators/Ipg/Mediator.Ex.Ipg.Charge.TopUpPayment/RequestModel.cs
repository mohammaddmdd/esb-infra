using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Ex.Ipg.Charge.TopUpPayment
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:16)=>1114")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:12)=>2319")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(3:4)=>1114")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064;Length(2:2)=>1114")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064;Length(2:2)=>1114")]
        public string ExpireYear { get; set; }

        public string Email { get; set; }

        public string ClientIP { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string TransactionDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;WhiteList(Unknown,Internet,Kiosk,Mobile,Telephone,Internal,PayPal,MobileWAP,Pos,PinPad,ATM,USSD,InternetBank,EpayPayPal,MobileSMS,MobileBank,PayPalSMS,PayPalUSSD,PayPalTV,KioskCard,MobileBankSMS,MobileBankGPRS,MobileGPRS,PayPalTelephone,Finix,ESB,Pod,PayMakers)=>1194")]
        public string Terminal { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long MerchantCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TerminalCode { get; set; }

        public string ProductCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CardAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Mobile { get; set; }

        public string CardHolderMobileNo { get; set; }

        public string AppName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChargeCompany { get; set; }

        public string VerifyIndex { get; set; }
        
        internal string SetIpgRequest()
        {
            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                      <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <soap:Body>
                          <ChargeTopupPayment xmlns=""http://gateway.fanap.co.ir/"">
                            <merchantCode>{MerchantCode}</merchantCode>
                            <terminalCode>{TerminalCode}</terminalCode>
                            <chargeCompany>{ChargeCompany}</chargeCompany>
                            <cardnumber>{CardNumber}</cardnumber>
                            <pin2>{Pin2}</pin2>
                            <cvv2>{Cvv2}</cvv2>
                            <expireMonth>{ExpireMonth}</expireMonth>
                            <expireYear>{ExpireYear}</expireYear>
                            <cardAmount>{CardAmount}</cardAmount>
                            <email>{Email ?? string.Empty}</email>
                            <phoneNumber>{Mobile}</phoneNumber>
                            <topupType>{ProductCode}</topupType>
                            <clientIP>{ClientIP ?? string.Empty}</clientIP>
                            <loadCard>0</loadCard>
                            <additionalData></additionalData>
                            <terminal>{Terminal}</terminal>
                            <transactionDate>{TransactionDate ?? string.Empty}</transactionDate>
                            <seqCounter>0</seqCounter>
                            <destCommandID>0</destCommandID>
                            <appName>{AppName ?? string.Empty}</appName>
                            <verifyIndex>{VerifyIndex ?? string.Empty}</verifyIndex>
                            <invoiceUID>0</invoiceUID>
                            <language>Fa</language>
                            <cardHolderMobileNo>{CardHolderMobileNo ?? string.Empty}</cardHolderMobileNo>
                          </ChargeTopupPayment>
                        </soap:Body>
                      </soap:Envelope>";
        }
    }
}

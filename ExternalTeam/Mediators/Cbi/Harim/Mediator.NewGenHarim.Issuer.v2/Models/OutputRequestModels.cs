using Mediator.NewGenHarim.Issuer.v2.Models.SubModels;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.NewGenHarim.Issuer.v2.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("encOtpRequestData")]
        public EncOtpRequestData EncOtpRequestData { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("acquire")]
        public string Acquire { get; set; }

        [JsonProperty("terminalTypeCode")]
        public string TerminalTypeCode { get; set; }

        [JsonProperty("prCode")]
        public string PrCode { get; set; }

        [JsonProperty("mcc")]
        public string Mcc { get; set; }

        [JsonProperty("cardAcceptorId")]
        public string CardAcceptorId { get; set; }

        [JsonProperty("cardAcceptorName")]
        public string CardAcceptorName { get; set; }

        [JsonProperty("cardAcceptorUrl")]
        public string CardAcceptorUrl { get; set; }

        [JsonProperty("cardAcceptorEmail")]
        public string CardAcceptorEmail { get; set; }

        [JsonProperty("cardAcceptorTel")]
        public string CardAcceptorTel { get; set; }

        public static OutputRequest Set(InputRequest requestItem, EncOtpRequestData encriptedCardInfo)
        {
            if (requestItem == null)
                return null;

            return new OutputRequest
            {
                Trace = requestItem.Trace,
                CorrelationId = requestItem.CorrelationId,
                EncOtpRequestData = encriptedCardInfo,
                Amount = requestItem.Amount,
                Acquire = requestItem.Acquire,
                TerminalTypeCode = requestItem.TerminalTypeCode,
                PrCode = requestItem.PrCode,
                Mcc = requestItem.Mcc,
                CardAcceptorId = requestItem.CardAcceptorId,
                CardAcceptorName = requestItem.CardAcceptorName.ToSafeString(),
                CardAcceptorUrl = requestItem.CardAcceptorUrl.ToSafeString(),
                CardAcceptorEmail = requestItem.CardAcceptorEmail.ToSafeString(),
                CardAcceptorTel = requestItem.CardAcceptorTel.ToSafeString()
            };
        }
    }

    public class CmsOutputRequest
    {
        public static string Set(InputRequest inputRequest, MediatorConfiguration mediatorConfiguration)
        {            

            return $"{mediatorConfiguration.CmsUrl}?" +
                   "serviceName=generateOTP&" +
                   $"userName={mediatorConfiguration.CMSHttpUsername}&" +
                   $"password={mediatorConfiguration.CMSHttpPassword}&" +
                   $"cardPAN={inputRequest.OtpRequestData.CardInfo.Pan}&" +
                   $"trace={inputRequest.Trace}&" +
                   $"amount={inputRequest.Amount}&" +
                   ((inputRequest.PrCode.ToSafeInt() != 1 && inputRequest.PrCode != "20" && inputRequest.PrCode != "71") ? $"prCode={inputRequest.PrCode}&" : "") +
                   $"cardAcceptorName={inputRequest.CardAcceptorName}&" +
                   $"acceptorTerminalId={inputRequest.AcceptorTerminalId}&" +
                   $"acquire={inputRequest.Acquire}&" +
                   $"cardAcceptorEmail={inputRequest.CardAcceptorEmail}&" +
                   $"cardAcceptorId={inputRequest.CardAcceptorId}&" +
                   $"cardAcceptorTel={inputRequest.CardAcceptorTel}&" +
                   $"cardAcceptorUrl={inputRequest.CardAcceptorUrl}&" +
                   $"correlationId={inputRequest.CorrelationId}&" +
                   $"mcc={inputRequest.Mcc}&" +
                   $"otpRequesterId={inputRequest.OtpRequesterId}&" +
                   $"terminalTypeCode={inputRequest.TerminalTypeCode}&" +
                   $"payeeCard={inputRequest.OtpRequestData.PayeeCard}&" +
                   $"expireDate={inputRequest.OtpRequestData.CardInfo.ExpireDate}&" +
                   $"cvv2={inputRequest.OtpRequestData.CardInfo.Cvv2}&" +
                   $"sendSMS={true}&" +
                   $"secondPin={inputRequest.OtpRequestData.CardInfo.SecondPin}";
        }
    }

    public class CmsIssuerQueueOutputRequest
    {
        #region PROPERTIES

        [JsonProperty("cardPAN")]
        public string CardPan { get; set; }

        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("amount")]
        public double Amount { get; set; }

        [JsonProperty("acquire")]
        public string Acquire { get; set; }

        [JsonProperty("terminalTypeCode")]
        public string TerminalTypeCode { get; set; }

        [JsonProperty("prCode")]
        public string PrCode { get; set; }

        [JsonProperty("cardAcceptorName")]
        public string CardAcceptorName { get; set; }
        [JsonProperty("sendSMS")]
        public bool SendSms { get; set; }

        [JsonProperty("cardAcceptorId")]
        public string CardAcceptorId { get; set; }

        [JsonProperty("payeeCard")]
        public string PayeeCard { get; set; }

        [JsonProperty("getOtpType")]
        public long GetOtpType { get; set; }

        [JsonProperty("pinType")]
        public int? PinType { get; set; }

        #endregion

        public static CmsIssuerQueueOutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var output = new CmsIssuerQueueOutputRequest
            {
                Acquire = inputRequest.Acquire,
                Amount = inputRequest.Amount.ToSafeDouble(),
                CardAcceptorId = inputRequest.CardAcceptorId,
                CardAcceptorName = inputRequest.CardAcceptorName,
                CardPan = inputRequest.OtpRequestData.CardInfo.Pan,
                GetOtpType = 1,
                PayeeCard = inputRequest.OtpRequestData.PayeeCard,
                //PinType = inputRequest.PinType.HasValue ? inputRequest.PinType.Value : null,
                TerminalTypeCode = inputRequest.TerminalTypeCode,
                PrCode = inputRequest.PrCode,
                SendSms = true,
                Trace = inputRequest.Trace
            };
            return output;
        }

    }
}

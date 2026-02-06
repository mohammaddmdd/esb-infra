using Mediator.Harim.Issuer.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;

namespace Mediator.Harim.Issuer.Models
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

            return new OutputRequest()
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
        public static string Set(MediatorConfiguration mediatorConfiguration, InputOtpRequestData inputOtpRequestData, InputRequest inputRequest, string trace)
        {
            if (mediatorConfiguration == null || inputOtpRequestData?.CardInfo == null || inputRequest == null)
                return null;

            return $"{mediatorConfiguration.CmsUrl}?" +
                   "serviceName=generateOTP&" +
                   $"userName={mediatorConfiguration.CMSHttpUsername}&" +
                   $"password={mediatorConfiguration.CMSHttpPassword}&" +
                   $"cardPAN={inputOtpRequestData.CardInfo.Pan}&" +
                   $"trace={trace}&" +
                   $"amount={inputRequest.Amount}";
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

        [JsonProperty("cardAcceptorId")]
        public string CardAcceptorId { get; set; }

        /*[JsonProperty("sendSMS")]
        public bool SendSms { get; set; }

        [JsonProperty("payeeCard")]
        public string PayeeCard { get; set; }

        [JsonProperty("getOtpType")]
        public long GetOtpType { get; set; }

        [JsonProperty("pinType")]
        public int? PinType { get; set; }*/

        #endregion

        public static CmsIssuerQueueOutputRequest Create(InputRequest inputRequest, InputOtpRequestData inputOtpRequestData, int clientId,string trace)
        {
            if (inputRequest is null)
                return null;

            var output = new CmsIssuerQueueOutputRequest
            {
                Acquire = inputRequest.Acquire,
                Amount = inputRequest.Amount.ToSafeDouble(),
                CardAcceptorId = clientId.ToString(),
                CardAcceptorName = inputRequest.CardAcceptorName,
                CardPan = inputOtpRequestData.CardInfo.Pan,
                //GetOtpType = (int)inputRequest.GetOtpType,
                //PayeeCard = inputRequest.Action,
                //PinType = inputRequest.PinType.HasValue ? inputRequest.PinType.Value : null,
                TerminalTypeCode = inputRequest.TerminalTypeCode,
                PrCode = inputRequest.PrCode ,
                //SendSms = inputRequest.SendSMS,
                Trace = trace
            };
            return output;
        }
    }
}

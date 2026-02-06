using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Harim.General.Models.SubModels;
using Newtonsoft.Json;
using System;
using Renci.SshNet.Messages;
using System.Diagnostics;

namespace Mediator.Harim.General.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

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


        [JsonProperty("cardAcceptorName")]
        public string CardAcceptorName { get; set; }

        [JsonProperty("cardAcceptorUrl")]
        public string CardAcceptorUrl { get; set; }

        [JsonProperty("cardAcceptorEmail")]
        public string CardAcceptorEmail { get; set; }

        [JsonProperty("cardAcceptorTel")]
        public string CardAcceptorTel { get; set; }
    }
    public class AcquiryOutputRequest : OutputRequest
    {
        [JsonProperty("cardAcceptorId")]
        public int CardAcceptorId { get; set; }

        [JsonProperty("encCardInfo")]
        public EncOtpRequestData EncCardInfo { get; set; }
        public static AcquiryOutputRequest Create(InputRequest inputRequest, MediatorConfiguration mediatorOptions, EncOtpRequestData encryptedCardInfo, long sequenceNumber, int clientId, string clientName)
        {
            if (inputRequest == null)
                return null;

            return new AcquiryOutputRequest()
            {
                Trace = sequenceNumber.ToString().PadLeft(8, '0'),
                EncCardInfo = encryptedCardInfo,
                Amount = inputRequest.Amount,
                Acquire = mediatorOptions.HarimAcquire,
                TerminalTypeCode = inputRequest.TerminalTypeCode,
                PrCode = inputRequest.Action,
                Mcc = mediatorOptions.HarimMcc,
                CardAcceptorId = clientId,
                CardAcceptorName = clientName,
                CardAcceptorUrl = inputRequest.CardAcceptorUrl,
                CardAcceptorEmail = inputRequest.CardAcceptorEmail,
                CardAcceptorTel = mediatorOptions.CardAcceptorTel
            };

        }

    }
    public class TosanOutputRequest : OutputRequest
    {
        [JsonProperty("cardAcceptorId")]
        public string CardAcceptorId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("encOtpRequestData")]
        public EncOtpRequestData EncOtpRequestData { get; set; }


        public static TosanOutputRequest Create(InputRequest inputRequest, MediatorConfiguration mediatorOptions, EncOtpRequestData encryptedCardInfo, long sequenceNumber, int clientId, string clientName)
        {
            if (inputRequest is null) return null;
            return new TosanOutputRequest()
            {

                Trace = sequenceNumber.ToString().PadLeft(8, '0'),
                CorrelationId = Guid.NewGuid().ToString().Replace("-", string.Empty),
                EncOtpRequestData = encryptedCardInfo,
                Amount = inputRequest.Amount,
                Acquire = mediatorOptions.HarimAcquire,
                TerminalTypeCode = inputRequest.TerminalTypeCode,
                PrCode = inputRequest.Action,
                Mcc = mediatorOptions.HarimMcc,
                CardAcceptorId = clientId.ToSafeString(),
                CardAcceptorName = clientName.ToSafeString(),
                CardAcceptorUrl = inputRequest.CardAcceptorUrl.ToSafeString(),
                CardAcceptorEmail = inputRequest.CardAcceptorEmail.ToSafeString(),
                CardAcceptorTel = mediatorOptions.CardAcceptorTel.ToSafeString()
            };
        }
    }
    public class CmsOutputRequest
    {
        #region PROPERTIES

        [JsonProperty("cardPAN")]
        public string CardPan { get; set; }

        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("amount")]
        public double Amount { get; set; }

        [JsonProperty("acquire", NullValueHandling = NullValueHandling.Ignore)]
        public string Acquire { get; set; }

        [JsonProperty("terminalTypeCode", NullValueHandling = NullValueHandling.Ignore)]
        public string TerminalTypeCode { get; set; }

        [JsonProperty("prCode", NullValueHandling = NullValueHandling.Ignore)]
        public string PrCode { get; set; }

        [JsonProperty("cardAcceptorName", NullValueHandling = NullValueHandling.Ignore)]
        public string CardAcceptorName { get; set; }

        [JsonProperty("cardAcceptorId", NullValueHandling = NullValueHandling.Ignore)]
        public string CardAcceptorId { get; set; }

        [JsonProperty("payeeCard", NullValueHandling = NullValueHandling.Ignore)]
        public string PayeeCard { get; set; }

        [JsonProperty("getOtpType")]
        public int? GetOtpType { get; set; }

        [JsonProperty("pinType", NullValueHandling = NullValueHandling.Ignore)]
        public int? PinType { get; set; }

        #endregion

        public static CmsOutputRequest Create(InputRequest inputRequest, MediatorConfiguration mediatorOptions, int clientId, string clientName, long sequenceNumber)
        {
            if (inputRequest is null)
                return null;          
            var output = new CmsOutputRequest
            {
                Acquire = !string.IsNullOrEmpty(mediatorOptions.HarimAcquire) ? mediatorOptions.HarimAcquire : null,
                Amount = inputRequest.Amount.ToSafeDouble(),
                CardAcceptorId = clientId.ToString(),
                CardAcceptorName = !string.IsNullOrEmpty(clientName) ? clientName : null,
                CardPan = inputRequest.CardNumber,
                GetOtpType = (int)inputRequest.GetOtpType,               
                PinType = inputRequest.PinType ?? null,
                //TerminalTypeCode = !string.IsNullOrEmpty(inputRequest.TerminalTypeCode) ? inputRequest.TerminalTypeCode : null,
                PrCode = inputRequest.Action != "71" ? inputRequest.Action : null,
                Trace = sequenceNumber.ToString().PadLeft(8, '0')
            };
            return output;
        }
    }
}

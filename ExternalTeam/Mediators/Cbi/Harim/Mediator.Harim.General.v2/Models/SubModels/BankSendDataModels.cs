using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Newtonsoft.Json;

namespace Mediator.Harim.General.v2.Models.SubModels
{
    public class SendData
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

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

        [JsonProperty("cardAcceptorName")]
        public string CardAcceptorName { get; set; }

        [JsonProperty("cardAcceptorUrl")]
        public string CardAcceptorUrl { get; set; }

        [JsonProperty("cardAcceptorEmail")]
        public string CardAcceptorEmail { get; set; }

        [JsonProperty("cardAcceptorTel")]
        public string CardAcceptorTel { get; set; }
    }

    public class BankSendData : SendData
    {
        [JsonProperty("cardAcceptorId")]
        public int CardAcceptorId { get; set; }

        [JsonProperty("acceptorTerminalId")]
        public string AcceptorTerminalId { get; set; }

        [JsonProperty("otpRequesterId")]
        public string OtpRequesterId { get; set; }

        public static BankSendData Create(EncOtpRequestData encryptedCardInfo, InputRequest inputRequest, int clientId, MediatorConfiguration mediatorConfiguration,long seqNumber,string harimAcquire)
        {
            if (inputRequest == null)
                return null;

            return new BankSendData
            {
                Trace = seqNumber.ToString().PadLeft(8, '0'),
                EncOtpRequestData = encryptedCardInfo,
                Amount = inputRequest.Amount,
                Acquire = harimAcquire,
                TerminalTypeCode = inputRequest.TerminalTypeCode,
                PrCode = inputRequest.Action,
                Mcc = mediatorConfiguration.HarimMcc,
                CardAcceptorId = clientId,
                CardAcceptorName = inputRequest.CardAcceptorName,
                CardAcceptorUrl = inputRequest.CardAcceptorUrl,
                CardAcceptorEmail = inputRequest.CardAcceptorEmail,
                CardAcceptorTel = mediatorConfiguration.CardAcceptorTel,
                AcceptorTerminalId = !string.IsNullOrWhiteSpace(inputRequest.AcceptorTerminalId) ? inputRequest.AcceptorTerminalId : "00000115",
                OtpRequesterId = !string.IsNullOrWhiteSpace(inputRequest.OtpRequesterId) ? inputRequest.OtpRequesterId : null
            };
        }

    }

    public class TaavonSendData : SendData
    {
        [JsonProperty("cardAcceptorId")]
        public string CardAcceptorId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        public static TaavonSendData Create(DispatcherMessage dispatcherMessage, long sequenceNumber, EncOtpRequestData encryptedCardInfo, InputRequest inputRequest, string harimAcquire, string harimMcc, string cardAcceptorTel)
        {
            if (inputRequest == null)
                return null;

            return new TaavonSendData
            {
                Trace = sequenceNumber.ToString().PadLeft(8, '0'),
                CorrelationId = Guid.NewGuid().ToString().Replace("-", string.Empty),
                EncOtpRequestData = encryptedCardInfo,
                Amount = inputRequest.Amount,
                Acquire = harimAcquire,
                TerminalTypeCode = inputRequest.TerminalTypeCode,
                PrCode = inputRequest.Action,
                Mcc = harimMcc,
                CardAcceptorId = dispatcherMessage.ClientId.ToSafeString(),
                CardAcceptorName = dispatcherMessage.Client.Name,
                CardAcceptorUrl = inputRequest.CardAcceptorUrl.ToSafeString(),
                CardAcceptorEmail = inputRequest.CardAcceptorEmail.ToSafeString(),
                CardAcceptorTel = cardAcceptorTel.ToSafeString()
            };
        }
    }
}

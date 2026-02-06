using System;
using Mediator.Harim.General.v2.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Harim.General.v2.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, MediatorConfiguration mediatorConfiguration, int clientId, long sequenceNumber, string harimAcquire)
        {
            if (inputRequest == null)
                return null;

            return $@"{mediatorConfiguration.CmsUrl}?" +
                "serviceName=generateOTP&" +
                $"userName={mediatorConfiguration.CmsHttpUsername}&" +
                $"password={mediatorConfiguration.CmsHttpPassword}&" +
                $"cardPAN={inputRequest.CardNumber}&" +
                $"trace={sequenceNumber.ToString().PadLeft(8, '0')}&" +
                $"amount={inputRequest.Amount}&" +
                (inputRequest.Action != "71" ? $"prCode={inputRequest.Action}&" : "") +
                ((inputRequest.Action.ToSafeInt() != 1 && inputRequest.Action != "20" && inputRequest.Action != "71") ? $"prCode={inputRequest.Action}&" : "") +
                $"cardAcceptorName={inputRequest.CardAcceptorName}&" +
                $"acceptorTerminalId={inputRequest.AcceptorTerminalId}&" +
                $"acquire={harimAcquire}&" +
                $"cardAcceptorEmail={inputRequest.CardAcceptorEmail}&" +
                $"cardAcceptorId={clientId}&" +
                $"cardAcceptorTel={mediatorConfiguration.CardAcceptorTel}&" +
                $"cardAcceptorUrl={inputRequest.CardAcceptorUrl}&" +
                $"correlationId={Guid.NewGuid().ToString().Replace("-", "")}&" +
                $"mcc={mediatorConfiguration.HarimMcc}&" +
                $"otpRequesterId={inputRequest.OtpRequesterId}&" +
                $"terminalTypeCode={inputRequest.TerminalTypeCode}&" +
                $"payeeCard={inputRequest.PayeeCard}&" +
                //$"sendSMS={request.SendSMS}&" +
                $"getOtpType={(int)inputRequest.GetOtpType}&" +
                "expireDate=&" +
                "cvv2=&" +
                "secondPin=&" +
                $"pinType={(inputRequest.PinType != null ? inputRequest.PinType : string.Empty)}";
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
        public int GetOtpType { get; set; }

        [JsonProperty("pinType", NullValueHandling = NullValueHandling.Ignore)]
        public int? PinType { get; set; }

        #endregion
        public static CmsOutputRequest Create(InputRequest inputRequest, int clientId, long sequenceNumber, string harimAcquire)
        {
            if (inputRequest is null)
                return null;

            var output = new CmsOutputRequest
            {
                Acquire = harimAcquire,
                Amount = inputRequest.Amount.ToSafeDouble(),
                CardAcceptorId = clientId.ToString(),
                CardAcceptorName = !string.IsNullOrEmpty(inputRequest.CardAcceptorName) ? inputRequest.CardAcceptorName : null,
                CardPan = inputRequest.CardNumber,
                GetOtpType = (int)inputRequest.GetOtpType,
                PayeeCard = !string.IsNullOrEmpty(inputRequest.PayeeCard) ? inputRequest.PayeeCard : null,
                PinType = inputRequest.PinType ?? null,
                TerminalTypeCode = !string.IsNullOrEmpty(inputRequest.TerminalTypeCode) ? inputRequest.TerminalTypeCode : null,
                PrCode = inputRequest.Action != "71" ? inputRequest.Action : null,                
                Trace = sequenceNumber.ToString().PadLeft(8, '0'),

            };
            return output;
        }
    }
}

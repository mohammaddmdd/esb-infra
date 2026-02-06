using Newtonsoft.Json;

namespace Mediator.Shaparak.Hub.RequestOtp.Models
{
    public class OutputRequest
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
        public int TerminalType { get; set; }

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

        internal static OutputRequest Create(InputRequest inputRequest, string sourcePan, string securityFactor, int securityType)
        {
            if (inputRequest == null) return null;
            return new OutputRequest
            {
                AcceptorCode = inputRequest.AcceptorCode,
                AcceptorName = inputRequest.AcceptorName,
                TerminalNumber = inputRequest.TerminalNumber,
                TerminalType = inputRequest.TerminalType,
                AccessAddress = inputRequest.AccessAddress,
                Amount = inputRequest.Amount,
                ApprovalCode = inputRequest.ApprovalCode,
                DestinationPAN = inputRequest.DestinationPAN,
                Iin = inputRequest.Iin,
                Rrn = inputRequest.RefrenceNumber,
                SecurityFactor = securityFactor,
                SecurityType = securityType,
                SourcePAN = sourcePan,
                Stan = inputRequest.SeqNumber,
                TrackingNumber = inputRequest.TrackingNumber,
                TransactionType = inputRequest.TransactionType
            };
        }
    }
}

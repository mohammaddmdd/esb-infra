using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models
{
    public class OutputRequest
    {
        public string Sender { get; set; }
        public string Guid { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public long? Rial { get; set; }

        [JsonProperty("pan")]
        public string Pan { get; set; }
        public long TraceNo { get; set; }
        public long ReferenceNo { get; set; }
        public long? BranchIndex { get; set; }
        public long? RegionIndex { get; set; }
        public string CallDate { get; set; }
        public string TransactionDate { get; set; }
        public string CallTime { get; set; }
        public string TransactionTime { get; set; }
        public long ProductId { get; set; }
        public long TerminalType { get; set; }
        public string TerminalCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string user, string guid, string sender)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(guid) || string.IsNullOrWhiteSpace(sender))
                return null;
            return new OutputRequest
            {
                Sender = sender,
                BillId = inputRequest.BillId,
                PaymentId = inputRequest.PaymentId,
                Rial = inputRequest.Rial,
                Pan = inputRequest.Pan,
                TraceNo = inputRequest.TraceNo,
                ReferenceNo = inputRequest.ReferenceNo,
                BranchIndex = inputRequest.BranchIndex,
                RegionIndex = inputRequest.RegionIndex,
                CallDate = inputRequest.CallDate,
                TransactionDate = inputRequest.TransactionDate,
                CallTime = inputRequest.CallTime,
                TransactionTime = inputRequest.TransactionTime,
                ProductId = inputRequest.ProductId,
                TerminalType = inputRequest.TerminalType,
                TerminalCode = inputRequest.TerminalCode,
                Guid = $"{user}{DateTime.Now:yyyyMMddHHmmssfff}{guid}"
            };
        }
    }
}

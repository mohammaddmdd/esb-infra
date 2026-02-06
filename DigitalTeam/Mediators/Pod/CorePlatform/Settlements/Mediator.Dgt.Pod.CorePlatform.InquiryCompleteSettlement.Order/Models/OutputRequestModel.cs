namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Order.Models
{
    public class OutputRequest
    {
        public string UserId { get; set; }

        public string StatusCode { get; set; }

        public string Currency { get; set; }

        public decimal? FromAmount { get; set; }

        public decimal? ToAmount { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string UniqueId { get; set; }

        public string Wallet { get; set; }

        public long? SettlementId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string ToolCode { get; set; }

        public string DestinationToolId { get; set; }

        public long? InvoiceId { get; set; }

        public string PaymentId { get; set; }

        public string ReferenceId { get; set; }

        public int Size { get; set; }

        public int Offset { get; set; }

        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest data, int size, int offset)
        {
            if (data == null)
                return null;

            var outputRequest = new OutputRequest
            {
                Offset = offset,
                Size = size,
                Currency = data.Currency,
                DestinationToolId = data.DestinationToolId,
                FirstName = data.FirstName,
                LastName = data.LastName,
                FromAmount = data.Amount,
                ToAmount = data.Amount,
                PaymentId = data.PaymentId,
                UniqueId = data.UniqueId,
                Wallet = data.Wallet,
                UserId = data.UserId,
                TransactionId = data.TransactionId,
                ToolCode = null,
                FromDate = null,
                ToDate = null,
                InvoiceId = null,
                ReferenceId = null,
                StatusCode = null,
                SettlementId = null
            };

            return outputRequest;
        }
    }
}
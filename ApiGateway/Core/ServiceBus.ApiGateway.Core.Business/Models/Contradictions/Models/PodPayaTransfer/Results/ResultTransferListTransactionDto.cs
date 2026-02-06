using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Results;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer
{
    public class ResultTransferListTransactionDto
    {
        public long? Id { get; set; }

        public ResultTransferListCustomerProfileDto CustomerProfile { get; set; }

        public string RequestDate { get; set; }

        public string TransferDate { get; set; }

        public string CancelDate { get; set; }

        public decimal? Amount { get; set; }

        public string TransactionId { get; set; }

        public string Description { get; set; }

        public string ToolId { get; set; }

        public string ToolCode { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        public ResultTransferListDestUserDto DestUser { get; set; }
    }
}
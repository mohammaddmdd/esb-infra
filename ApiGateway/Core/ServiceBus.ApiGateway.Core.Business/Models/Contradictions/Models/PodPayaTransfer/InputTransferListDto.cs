namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer
{
    public class InputTransferListDto
    {
        public int Offset { get; set; }

        public int Size { get; set; }

        public string SrcUserId { get; set; }

        public string Wallet { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string Type { get; set; }

        public string FromAmount { get; set; }

        public string ToAmount { get; set; }

        public string TransactionId { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }
    }
}
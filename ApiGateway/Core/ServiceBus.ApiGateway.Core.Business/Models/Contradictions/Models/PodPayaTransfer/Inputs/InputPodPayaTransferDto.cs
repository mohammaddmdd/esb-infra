namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Inputs
{
    public class InputPodPayaTransferDto
    {
        public string SrcUserId { get; set; }

        public string SrcDepositNumber { get; set; }

        public string Amount { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string TransactionId { get; set; }

        public string Description { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string DetailType { get; set; }

        public string PaymentId { get; set; }

        public InputPodPayaTransferExtraInfoDto ExtraInfo { get; set; }
    }
}
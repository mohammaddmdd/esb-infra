using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CyberCardTransactions
{
    public class CyberCardTransaction : BaseTransactionModel
    {
        public string ReferenceNumber { get; set; }
        public string ErrorCode { get; set; }
    }
}

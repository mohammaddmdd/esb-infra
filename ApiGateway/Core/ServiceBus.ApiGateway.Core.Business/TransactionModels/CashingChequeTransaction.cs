
namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CashingChequeTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public string SayadId { get; set; }
        public string HolderIban { get; set; }
        public string DepositNumber { get; set; }
        public string DueDate { get; set; }
        public string Amount { get; set; }
        public int RsCode { get; set; }
        public string MetaData { get; set; }

    }
}

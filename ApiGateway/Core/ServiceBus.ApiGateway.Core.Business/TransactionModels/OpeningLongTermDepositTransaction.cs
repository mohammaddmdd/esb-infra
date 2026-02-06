namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class OpeningLongTermDepositTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public string CustomerNumber { get; set; }
        public string SignValidationStartDate { get; set; }
        public string RelationValidationStartDate { get; set; }
        public string SignValidationEndDate { get; set; }
        public string RelationValidationEndDate { get; set; }
        public string DeposType { get; set; }
        public string Currency { get; set; }
        public string SourceDeposit { get; set; }
        public string DestDeposit { get; set; }
        public string Amount { get; set; }
        public string PayaTransactionId { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }
        public string MetaData { get; set; }
    }
}

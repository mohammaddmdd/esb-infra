namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainOpeningLongTermDepositTransaction
    {
        public string CustomerNumber { get; set; }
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
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string EndPointAddress { get; set; }
        public string ErrorCode { get; set; }
        public string MetaData { get; set; }
    }
}
namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainCashInChequeTransaction
    {
        #region InputRequest

        public decimal? Amount { get; set; }

        public string DestinationIban { get; set; }

        public string SourceIban { get; set; }

        public string SayadId { get; set; }

        public string CashType { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string EndPointAddress { get; set; }
    }
}
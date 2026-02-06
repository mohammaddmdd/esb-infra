namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainReceivePodInstallmentTransaction
    {
        #region InputRequest

        public long Amount { get; set; }

        public string SourceAccount { get; set; }

        public string InterestSourceAccount { get; set; }

        public string TransactionId { get; set; }

        public string EffectiveDate { get; set; }

        public string FileNumber { get; set; }

        public string Type { get; set; }

        public string AssuranceSerials { get; set; }

        public string UsedCosts { get; set; }

        public string TransactionCode { get; set; }

        public string Location { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        #region ESB

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string EndPointAddress { get; set; }

        public string MetaData { get; set; }

        #endregion
    }
}

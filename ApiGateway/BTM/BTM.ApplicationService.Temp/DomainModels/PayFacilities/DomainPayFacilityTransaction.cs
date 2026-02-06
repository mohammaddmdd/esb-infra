namespace BTM.ApplicationService.Temp.DomainModels.PayFacilities
{
    public class DomainPayFacilityTransaction
    {
        #region InputRequest

        public string UserId { get; set; }

        public decimal? Amount { get; set; }

        public string FacilityType { get; set; }

        public string BankAccount { get; set; }
        public string CoreAccountNumber { get; set; }
        public string CoreAccountType { get; set; }
        public string FileNumber { get; set; }
        public string Location { get; set; }
        public string EffectiveDate { get; set; }
        public string SourceDepositNumber { get; set; }


        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string EndPointAddress { get; set; }
    }
}
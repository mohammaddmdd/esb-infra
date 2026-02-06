using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.PayFacilityTransactions
{
    public class PayFacilityTransaction : BaseTransactionModel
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

        public string ErrorCode { get; set; }
    }
}
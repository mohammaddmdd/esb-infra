using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CashInChequeTransactions
{
    public class CashInChequeTransaction : BaseTransactionModel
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

        public string ErrorCode { get; set; }

        #endregion
    }
}
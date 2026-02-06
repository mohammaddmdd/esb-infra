

using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.FinalizePromissoryV3Transactions
{
    public class FinalizePromissoryV3Transaction : BaseTransactionModel
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedIssuePdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        #region SaftehResult

        public string PromissoryId { get; set; }

        public string MultiSignedIssuePdf { get; set; }

        #endregion
        public string ErrorCode { get; set; }

    }
}

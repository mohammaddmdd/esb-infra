using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.Domain.FinalizePublishPromissoryTransactions
{
    public class FinalizePublishPromissoryTransaction : BaseTransactionModel
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedPdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        public string ErrorCode { get; set; }

        #region SaftehResult

        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }

        #endregion
        
    }
}

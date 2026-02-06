using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.Domain.FinalizePromissoryHovitaV3Transactions
{
    public class FinalizePromissoryHovitaV3Transaction : BaseTransactionModel
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedPdf { get; set; }

        public string UnSignedPdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        #region SaftehResult

        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }

        #endregion
        public string ErrorCode { get; set; }
    }
}

using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.Domain.RejectSettlementTransaction
{
    public class RejectSettlementTransaction : BaseTransactionModel
    {
        #region InputRequest

        public string OriginalTransactionId { get; set; }

        public string SettlementId { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string ErrorCode { get; set; }
    }
}

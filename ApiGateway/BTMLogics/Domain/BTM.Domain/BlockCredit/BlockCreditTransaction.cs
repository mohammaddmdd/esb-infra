using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.Domain.BlockCredit
{
    public class BlockCreditTransaction : BaseTransactionModel
    {

        #region InputRequest
        public string HashCode { get; set; }

        public decimal? Amount { get; set; }

        public string Wallet { get; set; }

        public string PaymentTerminalType { get; set; }

        public string GroupType { get; set; }

        public string BlockType { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        public string ErrorCode { get; set; }

        #endregion
    }
}

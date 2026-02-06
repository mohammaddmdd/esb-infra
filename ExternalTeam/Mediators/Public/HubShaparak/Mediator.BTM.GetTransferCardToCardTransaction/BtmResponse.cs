using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BTM.GetTransferCardToCardTransaction
{
    public class BtmResponse
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<TransferCardTransactionModel> ResultData { get; set; }
    }

    public class TransferCardTransactionModel : TransferCardTransaction
    {
        public TransactionState State { get; set; }
    }
}

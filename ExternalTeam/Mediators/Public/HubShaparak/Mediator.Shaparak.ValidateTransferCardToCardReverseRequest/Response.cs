using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Shaparak.ValidateTransferCardToCardReverseRequest
{
    
    public class BTMResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string TransactionState { get; set; }
        public List<TransferCardTransactionModel> ResultData { get; set; } = new List<TransferCardTransactionModel>();
    }

    public class TransferCardTransactionModel : TransferCardTransaction
    {
        public TransactionState State { get; set; }
    }
}

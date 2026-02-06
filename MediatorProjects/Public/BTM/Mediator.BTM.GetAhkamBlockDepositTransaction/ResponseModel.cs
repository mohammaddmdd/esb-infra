using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.TransactionModels; 


namespace Mediator.BTM.GetAhkamBlockDepositTransaction
{
    class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public DepositStateChangesTransaction ResultData { get; set; }
    }
}

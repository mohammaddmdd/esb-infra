using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ahkam.UnblockDepositAmount
{
    class BtmResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public DepositStateChangesTransaction ResultData { get; set; }
    }
}

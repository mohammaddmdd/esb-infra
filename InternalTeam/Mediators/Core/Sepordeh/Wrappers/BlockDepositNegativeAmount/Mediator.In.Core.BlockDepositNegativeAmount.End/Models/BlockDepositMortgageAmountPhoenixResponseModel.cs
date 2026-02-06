using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.BlockDepositNegativeAmount.End.Models
{
    public class BlockDepositMortgageAmountPhoenixResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public ResultDataModel ResultData { get; set; }

        public class ResultDataModel
        {
            public string DepositNumber { get; set; }
            public string TraceNumber { get; set; }
            public string TransactionDate { get; set; }
        }
    }
}
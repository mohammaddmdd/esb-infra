using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnblockDepositWithdraw.End.Models
{
    public class UnblockDepositWithoutAmountPhoenixResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public BlockDepositWithoutAmountPhoenixResultDataModel ResultData { get; set; }
    }
    public class BlockDepositWithoutAmountPhoenixResultDataModel
    {
        public string DepositNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }
    }
}
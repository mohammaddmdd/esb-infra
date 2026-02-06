using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.BlockWithdraw.End.Models
{
    internal class BlockDepositWithoutAmountPhoenixResponseModel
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

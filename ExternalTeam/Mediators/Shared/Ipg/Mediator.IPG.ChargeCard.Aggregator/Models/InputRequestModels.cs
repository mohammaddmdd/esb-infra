using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.ChargeCard.Aggregator.Models.SubModels;

namespace Mediator.IPG.ChargeCard.Aggregator.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
        
        public ResultDataChargeCardResponse ResultData { get; set; }        
    }
}

using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models.SubModels;

namespace Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models
{
    public class GlobalResponseInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public InputResultData ResultData { get; set; }
    }
    public class InputResultData
    {
        public ScoreReportResponse ScoreReport { get; set; }
    }

    public class InputRequest
    {             
        public string NationalCode { get; set; }        
    }
}

using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Shared;
using Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models.SubModels;
using ResultData = Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models.SubModels.ResultData;

namespace Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, List<ScoreReportResult>  scoreReports)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(scoreReports)
            };
        }
    }
}

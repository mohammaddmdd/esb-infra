using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models.SubModels
{
    public class ScoreReportResponse
    {
        public int? Score { get; set; }

        public string Description { get; set; }

        public string Risk { get; set; }
    }

    public class ScoreReportResult
    {
        public string NationalCode { get; set; }

        public string Status { get; set; }

        public int? Score { get; set; }

        public string Risk { get; set; }

        public string Description { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static ScoreReportResult Create(GlobalResponseInputRequest globalResponseInputRequest, InputRequest inputRequest)
        {
            return new ScoreReportResult
            {
                NationalCode = inputRequest?.NationalCode,
                Status = globalResponseInputRequest.RsCode == 1 ? "Success" : "Failed",
                Score = globalResponseInputRequest?.ResultData?.ScoreReport?.Score,
                Risk = globalResponseInputRequest?.ResultData?.ScoreReport?.Risk,
                Description = globalResponseInputRequest?.ResultData?.ScoreReport?.Description,
                ErrorList = globalResponseInputRequest.ErrorList
            };
        }
    }
}

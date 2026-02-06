using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultIssueDocument> Result { get; set; }

        public static ResultData Create(BaseResponse baseResponse, ResponseSuccess successResponse, ILogger logger)
        {
            if (baseResponse == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = baseResponse.ReferenceNumber,
                Count = baseResponse.Count,
                Ott = baseResponse.Ott,
                Result = successResponse?.Result?.Select(x => ResultIssueDocument.Create(x, logger)).ToList()
            };
        }
    }
}
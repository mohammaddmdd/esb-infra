using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models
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
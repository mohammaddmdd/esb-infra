using Mediator.Dgt.Pod.CorePlatform.CancelIssueDocument.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.CancelIssueDocument.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultIssueDocument> Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = response.Result?.Select(x => ResultIssueDocument.Create(x, logger)).ToList()
            };
        }
    }
}

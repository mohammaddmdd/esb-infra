using Mediator.In.Bi.InquiryScore.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.InquiryScore.Models
{
    internal class ResultData
    {
        public List<ResultInquiryScoreResult> InquiryScoreResult { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                InquiryScoreResult = response.Report?.Select(ResultInquiryScoreResult.Create).ToList()
            };
        }
    }
}
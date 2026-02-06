using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.BI.InquiryScore.Models.ResultModels;

namespace Test.Unit.Mediators.BI.InquiryScore.Models
{
    public class ResultDataTest
    {
        public List<ResultInquiryScoreResultTest> InquiryScoreResult { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                InquiryScoreResult = response.Report?.Select(ResultInquiryScoreResultTest.Create).ToList()
            };
        }
    }
}
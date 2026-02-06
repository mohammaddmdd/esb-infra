using Mediator.Dgt.Bi.CalculateCustomerScore.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Models
{
    public class ResultData
    {
        public List<ResultCustomerScore> CustomerScores { get; set; }

        public static ResultData Create(Response data)
        {
            if (data is null)
                return null;

            return new ResultData()
            {
                CustomerScores = data.Report?.Select(ResultCustomerScore.Create).ToList()
            };
        }
    }
}
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.LoadAdvisingAdvisorIlcCredit.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            return new ResultDataModel
            {
                Result = response.IlcCreditAdvisingAdvisorVO.Select(x => new Result
                {
                    AdvisorName = x.AdvisorName,
                    AdvisorCode = x.AdvisorCode,
                    AdvisorId = x.AdvisorId,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string AdvisorName { get; set; }
        public string AdvisorCode { get; set; }
        public string AdvisorId { get; set; }
    }
}

using Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public List<LoanPlanSrvResult> LoanPlanList { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                LoanPlanList = response.Result?.Select(LoanPlanSrvResult.Set).ToList(),
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott
            };
        }
    }
}

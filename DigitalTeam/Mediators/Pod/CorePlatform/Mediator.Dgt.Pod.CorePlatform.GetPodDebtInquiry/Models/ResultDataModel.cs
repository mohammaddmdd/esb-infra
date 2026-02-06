using Mediator.Dgt.Pod.CorePlatform.GetPodDebtInquiry.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.GetPodDebtInquiry.Models
{
    public class ResultData
    {
        public List<ResultDebt> Debts { get; set; }

        public int? Count { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Debts = response.Debts?.Select(ResultDebt.Create).ToList()
            };
        }
    }
}
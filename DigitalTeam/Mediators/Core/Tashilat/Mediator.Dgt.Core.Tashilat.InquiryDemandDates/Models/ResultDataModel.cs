using Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models
{
    public class ResultData
    {
        public List<ResultMoveToDemandsDatesVO> InquiryDemandDatesResult { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                InquiryDemandDatesResult = data.MoveToDemandsDatesVO?.Select(ResultMoveToDemandsDatesVO.Create).ToList()
            };
        }
    }
}

using Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models.ResponseModels;
using System.Collections.Generic;

namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models.ResultModels
{
    public class ResultMoveToDemandsDatesVO
    {
        public string InstallmentNumber { get; set; }

        public List<string> MoveToDemandsDate { get; set; }

        public static ResultMoveToDemandsDatesVO Create(ResponseMoveToDemandsDatesVO data)
        {
            if (data == null)
                return null;

            return new ResultMoveToDemandsDatesVO()
            {
                InstallmentNumber = data.InstallmentNumber,
                MoveToDemandsDate = data.MoveToDemandsDate?.MoveToDemandsDateItems
            };
        }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ManageLoanFileGuarantor.Models
{
    public class Result
    {
        public string GuarantorName { get; set; }
        public string GuarantorNumber { get; set; }
        public string GuarantorPercent { get; set; }
        public string FileNumber { get; set; }

    }

    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(List<LoanFileGuarantorInfoVO> response, string fileNumber)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.Select(x => new Result()
                {
                    GuarantorName = x.GuarantorName,
                    GuarantorNumber = x.GuarantorNumber,
                    GuarantorPercent = x.GuarantorPercent,
                    FileNumber = fileNumber,
                }).ToList()
            };
        }
    }
}



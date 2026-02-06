using Mediator.In.Core.GetAllLoanFileSatusByCustomerNumber.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllLoanFileSatusByCustomerNumber.Models
{
    public class ResultDataModel
    {
        public bool HasLoanFile { get; set; }
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(LoanFileStatusVOByCustomerNumber response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                HasLoanFile = response.HasLoanFile,
                Result = response.LoanFileInformations?.LoanFileStatusInformationVO?.Select(x => new Result
                {
                    FileNumber = x?.FileNumber,
                    Status = x?.Status,
                    StatusCode = x?.StatusCode,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string FileNumber { get; set; }
        public string Status { get; set; }
        public string StatusCode { get; set; }
    }
}

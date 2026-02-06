using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.SearchLoanType.Models
{
    internal class ResultDataModel
    {
        internal static List<ResultData> Create(ResponseModel responseModel)
        {
            if (responseModel is null || responseModel.LoanTypeVOs is null)
            {
                return null;
            }

            if (responseModel.LoanTypeVOs.LoanTypeVO is not null && responseModel.LoanTypeVOs.LoanTypeVO.Any())
            {
                return responseModel.LoanTypeVOs.LoanTypeVO.Select(item => new ResultData
                {
                    Code = item.Code,
                    Description = item.Description
                }).ToList();
            }

            if (responseModel.LoanTypeVOs.LoanTypeVO2 is not null && responseModel.LoanTypeVOs.LoanTypeVO2.Any())
            {
                return responseModel.LoanTypeVOs.LoanTypeVO2.Select(item => new ResultData
                {
                    Code = item.Code,
                    Description = item.Description
                }).ToList();
            }

            return null;
        }
    }

    internal class ResultData
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }
}
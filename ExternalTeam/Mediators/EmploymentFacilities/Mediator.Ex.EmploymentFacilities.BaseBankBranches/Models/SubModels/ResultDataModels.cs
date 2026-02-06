using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.EmploymentFacilities.BaseBankBranches.Models.SubModels
{
    public class ResultData
    {
        public List<BankBranchResult> BankBranches { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                BankBranches = response.Data.Select(BankBranchResult.Set).ToList(),
            };
        }
    }
}

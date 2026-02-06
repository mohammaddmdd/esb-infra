using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels;
using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResultModels;
using System.Collections.Generic;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models
{
    public class ResultData
    {
        public List<ResultPolicies> Policies { get; set; }

        public static ResultData Set(PolicyParent data)
        {
            if (data == null)
                return null;
            
            return new ResultData()
            {
                Policies = ResultPolicies.Set(data.Policy),
            };
        }
    }
}

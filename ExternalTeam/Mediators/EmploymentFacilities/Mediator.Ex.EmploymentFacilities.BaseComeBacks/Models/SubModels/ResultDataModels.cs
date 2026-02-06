using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.EmploymentFacilities.BaseComeBacks.Models.SubModels
{
    public class ResultData
    {
        public List<ComeBackResult> ComeBacks { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                ComeBacks = response.Data.Select(ComeBackResult.Set).ToList(),
            };
        }
    }
}

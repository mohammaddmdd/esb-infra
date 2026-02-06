
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.EmploymentFacilities.BasePriorities.Models.SubModels
{
    public class ResultData
    {
        public List<PriorityResult> Priorities { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                Priorities = response.Data.Select(PriorityResult.Set).ToList() ,
            };
        }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.EmploymentFacilities.BaseActivities.Models.SubModels
{
    public class ResultData
    {
        public List<ActivityTypeResult> ActivityTypes { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                ActivityTypes = response.Data.Select(ActivityTypeResult.Set).ToList()
            };
        }
    }
}

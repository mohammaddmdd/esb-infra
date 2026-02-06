using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.EmploymentFacilities.BaseFacilityTypes.Models.SubModels
{
    public class ResultData
    {
        public List<FacilityResult> FacilityTypes { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                FacilityTypes = response.Data.Select(FacilityResult.Set).ToList()
            };
        }
    }
 }

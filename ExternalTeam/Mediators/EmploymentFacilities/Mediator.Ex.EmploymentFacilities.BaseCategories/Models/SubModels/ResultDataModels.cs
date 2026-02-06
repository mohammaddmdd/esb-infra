using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.EmploymentFacilities.BaseCategories.Models.SubModels
{
    public class ResultData
    {
        public List<CategoryResult> Categories { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                Categories = response.Data.Select(CategoryResult.Set).ToList(),
            };
        }
    }
}

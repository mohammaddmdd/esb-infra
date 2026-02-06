using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.EmploymentFacilities.BaseOrganizations.Models.SubModels
{
    public class ResultData
    {
        public List<OrganizationResult> Organizations { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any()) 
                return null;

            return new ResultData
            {
                Organizations = response.Data.Select(OrganizationResult.Set).ToList(),
            };
        }
    }
}


using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models.SubModels
{
    public class ResultData
    {
        public List<ServiceChangeInfoResult> ServiceChangeInfos { get; set; }

        public static ResultData Create(ResponseResult response)
        {
            if (response?.Data is null || !response.Data.Any())
                return null;

            return new ResultData
            {
                ServiceChangeInfos = response.Data.Select(ServiceChangeInfoResult.Set).ToList()
            };
        }
    }
}

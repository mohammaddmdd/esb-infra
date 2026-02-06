using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCenterService.Models.SubModels
{
    public class ResultData
    {
        public string CenterId { get; set; }

        public List<ServiceInfo> Data { get; set; }

        public string TotalCount { get; set; }

        public static ResultData Set(Response response)
        {
            if (response is null || (response.Data is null && response.CenterId is null && response.TotalCount is null)) return null;

            return new ResultData
            {
                CenterId = response.CenterId,
                Data = response.Data != null && response.Data.Any() ? response.Data.Select(ServiceInfo.Set).ToList() : null,
                TotalCount = response.TotalCount
            };
        }
    }
}

using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCenters.Models.SubModels
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public List<CenterResult> Centers { get; set; }

        public static ResultData Set(Response successResponse)
        {
            if (successResponse is null)
                return null;

            return new ResultData()
            {
                TotalCount = successResponse.TotalCount,
                Centers = successResponse.Data != null && successResponse.Data.Any() ? successResponse.Data.Select(CenterResult.Set).ToList() : null
            };
        }
    }
}

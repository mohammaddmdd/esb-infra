using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models
{
    public class ResultData
    {
        public List<InnerResultData> SearchDetails { get; set; }

        public static ResultData Create(List<SuccessResponse> successResponse)
        {
            if (!(successResponse?.Any()).GetValueOrDefault(false))
                return null;

            return new ResultData()
            {
                SearchDetails = successResponse?.Select(InnerResultData.Create).ToList()
            };
        }

    }
}

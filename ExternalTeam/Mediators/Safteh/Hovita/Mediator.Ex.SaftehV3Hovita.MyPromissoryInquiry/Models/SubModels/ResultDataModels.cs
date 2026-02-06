using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.SaftehV3Hovita.MyPromissoryInquiry.Models.SubModels
{
    public class ResultData
    {
        public List<PromissoryListResult> List { get; set; }

        public long? Count { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.Info is null)
                return null;

            return new ResultData
            {
                Count = response.Info.Count ?? 0,
                List = response.Info.List != null && response.Info.List.Any() ? response.Info.List.Select(PromissoryListResult.Set).ToList() : null
            };
        }
    }
}


using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Hovita.Barat.MyDraftInquiry.Models.SubModels
{
    public class ResultData
    {
        public List<DraftResult> List { get; set; }

        public int? Count { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                List = info.List.AnyNotNull() ? info.List.Select(DraftResult.Create).ToList() : new List<DraftResult>(),
                Count = info.Count,
            };
        }
    }
}

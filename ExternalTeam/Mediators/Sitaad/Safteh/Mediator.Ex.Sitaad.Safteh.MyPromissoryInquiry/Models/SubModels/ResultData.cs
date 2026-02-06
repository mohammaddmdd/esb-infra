using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels
{
    public class ResultData
    {

        public List<InfoItemResult> List { get; set; }

        public long? Count { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null)
                return null;

            return new ResultData
            {
                List = info.List.AnyNotNull() ? info.List.Select(InfoItemResult.Create).ToList() : null,
                Count = info.Count
            };
        }
    }
}
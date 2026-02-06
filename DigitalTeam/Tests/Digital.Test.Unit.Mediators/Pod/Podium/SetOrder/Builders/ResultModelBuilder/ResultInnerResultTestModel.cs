using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.ResultModelBuilder
{
    public class ResultInnerResultTest
    {
        public string OrderId { get; set; }

        public static ResultInnerResultTest Create(ResponseInnerResult data)
        {
            return new ResultInnerResultTest()
            {
                OrderId = data.OrderId
            };
        }
    }
}
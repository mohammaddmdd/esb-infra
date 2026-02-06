using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.ResultModels
{
    public class ResultInnerResult
    {
        public string OrderId { get; set; }

        public static ResultInnerResult Create(ResponseInnerResult data)
        {
            if (data == null)
                return null;

            return new ResultInnerResult()
            {
                OrderId = data.OrderId
            };
        }
    }
}

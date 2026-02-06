using Mediator.Dgt.Pod.Podium.SetOrder.Models;
using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.ResultModelBuilder
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResultTest Result { get; set; }

        public static ResultDataTest Create(Response response, ResponseInnerResult responseInnerResult)
        {
            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResultTest.Create(responseInnerResult)
            };
        }
    }
}
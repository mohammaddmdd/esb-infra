using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public ResultInnerResultTest Result { get; set; }

        public static ResultDataTest Create(Response response)
        {
            return new ResultDataTest()
            {
                ReferenceNumber = response.Reference,
                Result = ResultInnerResultTest.Create(response.Result)
            };
        }
    }
}
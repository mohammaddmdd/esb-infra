using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultInnerResultTest
    {
        public int? Count { get; set; }

        public List<ResultListTest> List { get; set; }

        public static ResultInnerResultTest Create(ResponseData data)
        {
            return new ResultInnerResultTest()
            {
                Count = data.Count,
                List = data.List?.Select(x => ResultListTest.Create(x)).ToList()
            };
        }
    }
}
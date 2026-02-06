using Digital.Test.Unit.Infrastructure;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.ResultModelBuilder
{
    public class ResultDataTest
    {
        public string TotalCount { get; set; }

        public string Status { get; set; }

        public string Price { get; set; }

        public string TrackerId { get; set; }

        public List<ResultContentTest> Content { get; set; }

        public static ResultDataTest Create(Response response)
        {
            if (response == null)
                return null;
            return new ResultDataTest()
            {
                TotalCount = response.TotalCount.ToSafeString(),
                Price = response.Price.ToSafeString(),
                TrackerId = response.TrackerId.ToSafeString(),
                Status = response.Status.ToSafeString(),
                Content = ResultContentTest.Create(response.Content)
            };
        }
    }
}
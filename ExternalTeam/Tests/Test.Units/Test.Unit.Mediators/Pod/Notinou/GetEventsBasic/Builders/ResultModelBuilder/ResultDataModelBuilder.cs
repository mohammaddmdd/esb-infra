using Mediator.Ex.Pod.GetEventsBasic.Models.ResponseModels;
using Mediator.Ex.Pod.GetEventsBasic.Models.ResultModels;
using System.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.GetEventsBasic.Shared;

namespace Test.Unit.Mediators.Pod.Notinou.GetEventsBasic.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                Price = response.Price,
                Status = response.Status,
                TotalCount = response.TotalCount,
                TrackerId = response.TrackerId,
                Content = response.Content.Select(c => new BasicEventsResult
                {
                    Id = c.Id,
                    BusinessActivation = c.BusinessActivation,
                    EventName = c.EventName,
                    InsertTimestamp = c.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeLongFormat),
                    UpdateTimestamp = c.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeLongFormat)
                }).ToList()
            };
        }
    }
}

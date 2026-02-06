using Mediator.Dgt.PodNotinou.GetProfileActions.Models;
using Mediator.Dgt.PodNotinou.GetProfileActions.Models.ResultModels;
using System.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Shared;

namespace Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Builders.ResultModelBuilder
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
                Content = response.Content.Select(c => new ResultActionProfile
                {
                    Id = c.Id,
                    ActionType = c.ActionType,
                    Name = c.Name,
                    PersianType = c.PersianType,
                    InsertTimestamp = c.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeLongFormat),
                    UpdateTimestamp = c.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeLongFormat)
                }).ToList()
            };
        }
    }
}

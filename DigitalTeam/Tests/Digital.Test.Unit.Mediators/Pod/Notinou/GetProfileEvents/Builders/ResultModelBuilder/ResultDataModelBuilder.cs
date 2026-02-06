using System.Collections.Generic;
using System.Linq;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Shared;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers;
using CommonHelper = Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Helpers.CommonHelper;
namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response)
        {
            return new ResultData()
            {
                TrackerId = response.TrackerId,
                Price = response.Price.ToSafeString(),
                TotalCount = response.TotalCount.ToSafeString(),
                Status = response.Status.ToSafeString(),
                Content = CreateResultContent(response.Content)
            };
        }
        private static List<ResultContent> CreateResultContent(List<ResponseContent> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultContent()
            {
                Description = e.Description,
                InsertTimestamp = e.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                UpdateTimestamp = e.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                EventName = e.EventName,
                EventId = e.EventId.ToSafeString(),
                Profiles = CreateResultProfile(e.Profiles),
                ProfileCount = e.ProfileCount.ToSafeString(),
            }).ToList();
        }
        private static List<ResultProfile> CreateResultProfile(List<ResponseProfile> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultProfile()
            {
                InsertTime = e.InsertTime.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                Conditions = CreateResultCondition(e.Conditions),
                PrimaryId = e.PrimaryId,
                PrimaryIdType = e.PrimaryIdType,
                SecondaryId = e.SecondaryId,
                SecondaryIdType = e.SecondaryIdType
            }).ToList();
        }
        private static List<ResultCondition> CreateResultCondition(List<ResponseCondition> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultCondition()
            {
                ConditionId = e.ConditionId.ToSafeString(),
                OriginId = e.OriginId.ToSafeString(),
                Original = e.Original.ToSafeString(),
                Priority = e.Priority.ToSafeString(),
                Active = e.Active.ToSafeString(),
                Customized = e.Customized.ToSafeString(),
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(e.ConditionStatement),
                ActionStatement = CommonHelper.ConvertCamelActionStatementToPascal(e.ActionStatement),
                TimeRestriction =CreateResultTimeRestriction(e.TimeRestriction),
            }).ToList();
        }
        private static List<ResultActionStatement> CreateResultActionStatement(List<ResponseActionStatement> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultActionStatement()
            {
                Action = e.Action,
                Type = e.Type,
                Name = e.Name,
                PType = e.PType
            }).ToList();
        }
        private static ResultTimeRestriction CreateResultTimeRestriction(ResponseTimeRestriction data)
        {
            if (data == null)
                return null;

            return new ResultTimeRestriction()
            {
                SendTime = data.SendTime,
                To = data.To,
                From = data.From
            };
        }
    }
}

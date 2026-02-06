using Mediator.Dgt.Pod.SSO.AddThings.Helpers;
using Mediator.Dgt.Pod.SSO.AddThings.Models.ResultModels;
using Mediator.Dgt.Pod.SSO.AddThings.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models
{
    public class ResultData
    {
        public bool? Active { get; set; }

        public ResultCreator Creator { get; set; }

        public string Description { get; set; }

        public string Id { get; set; }

        public string Name { get; set; }

        public string Metadata { get; set; }

        public ResultOwner Owner { get; set; }

        public string PersonId { get; set; }

        public List<ResultThingShareUserList> ThingShareUserList { get; set; }

        public string Title { get; set; }

        public string Type { get; set; }

        public List<ResultThingShareUserIdentity> ThingShareUserIdentity { get; set; }

        public List<ResultChildParent> ChildParents { get; set; }

        public string InsertTime { get; set; }

        public string InsertTimeShamsi { get; set; }

        public string UpdateTime { get; set; }

        public string UpdateTimeShamsi { get; set; }

        public static ResultData Create(Response data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Active = data.Active,
                Creator = ResultCreator.Create(data.Creator),
                Description = data.Description,
                Id = data.Id,
                Name = data.Name,
                Metadata = data.Metadata,
                Owner = ResultOwner.Create(data.Owner),
                PersonId = data.PersonId,
                ThingShareUserList = data.ThingShareUserList?.Select(ResultThingShareUserList.Create).ToList(),
                Title = data.Title,
                Type = data.Type,
                ThingShareUserIdentity = data.ThingShareUserIdentity?.Select(ResultThingShareUserIdentity.Create).ToList(),
                ChildParents = data.ChildParents?.Select(ResultChildParent.Create).ToList(),
                InsertTime = data.InsertTime.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                InsertTimeShamsi = data.InsertTimeShamsi,
                UpdateTime = data.UpdateTime.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTimeShamsi = data.UpdateTimeShamsi
            };
        }
    }
}
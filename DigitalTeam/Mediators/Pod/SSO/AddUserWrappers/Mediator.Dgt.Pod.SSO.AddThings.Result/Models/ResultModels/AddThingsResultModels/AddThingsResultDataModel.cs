using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddThings.Result.Models.ResultModels.AddThingsResultModels
{
    public class AddThingsResultData
    {
        public bool? Active { get; set; }

        public ResultCreator Creator { get; set; }

        public string Description { get; set; }

        public string Id { get; set; }

        public string Name { get; set; }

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
    }
}

using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Helpers;
using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResponseModels;
using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResultModels
{
    public class ResultBlock
    {
        public ResultBlockedIdentity BlockedIdentities { get; set; }

        public ResultPerformer Performer { get; set; }

        public ResultBlockedUser BlockedUser { get; set; }

        public string ActionType { get; set; }

        public string LastUpdate { get; set; }

        public string Description { get; set; }

        public static ResultBlock Create(ResponseBlock data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultBlock()
            {
                ActionType = data.ActionType,
                Description = data.Description,
                BlockedIdentities = ResultBlockedIdentity.Create(data.BlockedIdentities),
                BlockedUser = ResultBlockedUser.Create(data.BlockedUser),
                Performer = ResultPerformer.Create(data.Performer),
                LastUpdate = data.LastUpdate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}
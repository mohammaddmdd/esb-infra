using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResultModels
{
    internal class ResultProfileAction
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public long? ActionCount { get; set; }

        public List<ResultAction> Actions { get; set; }

        public static ResultProfileAction Create(ResponseContent data, ILogger logger)
        {
            if (data == null) return null;

            return new ResultProfileAction()
            {
                Actions = data.Actions?.Select(e => ResultAction.Create(e, logger)).ToList(),
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ActionCount = data.ActionCount
            };
        }
    }
}

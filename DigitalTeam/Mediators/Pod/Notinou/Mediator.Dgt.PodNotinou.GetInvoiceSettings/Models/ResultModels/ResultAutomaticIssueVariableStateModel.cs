using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultAutomaticIssueVariableState
    {
        public List<ResultExcess> Excess { get; set; }

        public bool? Match { get; set; }

        public List<ResultRequired> Required { get; set; }

        public bool? Warning { get; set; }

        public static ResultAutomaticIssueVariableState Create(ResponseAutomaticIssueVariableStateSrv data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultAutomaticIssueVariableState()
            {
                Excess = data.Excess?.Select(e => ResultExcess.Create(e, logger)).ToList(),
                Match = data.Match,
                Required = data.Required?.Select(e => ResultRequired.Create(e, logger)).ToList(),
                Warning = data.Warning
            };
        }
    }
}

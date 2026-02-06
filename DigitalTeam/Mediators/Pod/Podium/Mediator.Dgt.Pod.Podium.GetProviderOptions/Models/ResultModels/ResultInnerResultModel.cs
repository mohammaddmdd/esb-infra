using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResultModels
{
    public class ResultInnerResult
    {
        public List<ResultOption> Options { get; set; }

        public List<ResultAvailableOption> AvailableOptions { get; set; }

        public static ResultInnerResult Create(ResponseInnerResult data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultInnerResult()
            {
                Options = data.Options?.Select(e => ResultOption.Create(e)).ToList(),
                AvailableOptions = data.AvailableOptions?.Select(e => ResultAvailableOption.Create(e, logger)).ToList()
            };
        }
    }
}

using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResultModels
{
    public class ResultInnerResult
    {
        public int? Count { get; set; }

        public List<ResultList> List { get; set; }

        public static ResultInnerResult Create(ResponseData data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultInnerResult()
            {
                Count = data.Count,
                List = data.List?.Select(x => ResultList.Create(x, logger)).ToList()
            };
        }
    }
}
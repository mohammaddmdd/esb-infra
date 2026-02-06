using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models
{
    public class ResultData
    {
        public long? Total { get; set; }

        public int? Size { get; set; }

        public int? Offset { get; set; }

        public List<ResultBlock> BlockList { get; set; }

        public string ReferenceNumber { get; set; }

        public static ResultData Create(Response data, string referenceNumber, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Total = data.Total,
                Size = data.Size,
                Offset = data.Offset,
                ReferenceNumber = referenceNumber,
                BlockList = data.BlockList?.Select(x => ResultBlock.Create(x, logger)).ToList()
            };
        }
    }
}
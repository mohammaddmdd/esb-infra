using Microsoft.Extensions.Logging;
using System.Collections.Generic;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultBlockInfo> Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultBlockInfo.Create(response.Result, logger)
            };
        }
    }
}

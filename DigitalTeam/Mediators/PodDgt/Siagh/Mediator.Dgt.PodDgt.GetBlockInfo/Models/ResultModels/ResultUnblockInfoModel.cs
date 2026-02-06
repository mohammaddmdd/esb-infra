using Mediator.Dgt.PodDgt.GetBlockInfo.Helpers;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
using Mediator.Dgt.PodDgt.GetBlockInfo.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
{
    public class ResultUnblockInfo
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultIssuer Issuer { get; set; }

        public ResultUnblockInfoLetter UnblockInfoLetter { get; set; }

        public string Context { get; set; }

        public static List<ResultUnblockInfo> Create(List<ResponseUnblockInfo> data, ILogger logger)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultUnblockInfo()
            {
                Id = e.Id,
                CreationDate = e.CreationDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                Issuer = ResultIssuer.Create(e.Issuer),
                UnblockInfoLetter = ResultUnblockInfoLetter.Create(e.UnblockInfoLetterSrv,logger),
                Context = e.Description
            }).ToList();
        }
    }
}

using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Helpers;
using System.Linq;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Shared;

namespace Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models.ResultModels
{
    public class ResultUnblockInfoList
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultBlockedUser Issuer { get; set; }

        public ResultUnblockInfoLetter UnblockInfoLetter { get; set; }

        public string Context { get; set; }

        public static List<ResultUnblockInfoList> Create(List<ResponseUnblockInfoSrvList> data, ILogger logger)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultUnblockInfoList()
            {
                Id = e.Id,
                CreationDate = e.CreationDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                Issuer = ResultBlockedUser.Create(e.Issuer),
                UnblockInfoLetter = ResultUnblockInfoLetter.Create(e.UnblockInfoLetterSrv, logger),
                Context = e.Description
            }).ToList();
        }
    }
}

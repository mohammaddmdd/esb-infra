using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Helper;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResultModels
{
    public class ResultUnblockInfoList
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultBlockedUser Issuer { get; set; }

        public ResultUnblockInfoLetter UnblockInfoLetter { get; set; }

        public string Context { get; set; }

        public string CancelDate { get; set; }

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
                Context = e.Description,
                CancelDate = e.CancelDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
            }).ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IReverseManager
    {
        Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId);
        Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId);
    }
}

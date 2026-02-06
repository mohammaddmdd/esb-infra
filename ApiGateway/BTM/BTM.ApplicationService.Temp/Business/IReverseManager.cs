using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IReverseManager
    {
        public TransactionKind TransactionKind { get; }
        Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null);
        Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null);
    }

    //public interface ISameSession
    //{
    //    Task<(bool isSucces, int from, int to)> GetSameSessionRange(string trxId, int samesessionFlowIndex);

    //}
}

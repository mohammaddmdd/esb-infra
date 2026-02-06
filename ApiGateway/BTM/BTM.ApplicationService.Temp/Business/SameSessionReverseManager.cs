//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using BTM.ApplicationService.Temp.Helpers;
//using BTM.Domain.IssueTransactions;
//using Microsoft.Extensions.Logging;
//using Polly;
//using ServiceBus.ApiGateway.BTM.DomainModels;
//using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
//using ServiceBus.ApiGateway.BTM.ResponseModels;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

//namespace ServiceBus.ApiGateway.BTM.Business
//{
//    public class SameSessionReverseManager : IReverseManager, ISameSession
//    {
//        private readonly ILogger _logger;
//        private readonly Options _options;
//        private readonly IReverseHandler _reverseHandler;
//        private readonly IProcessReverseResponse _processServiceCall;
//        public TransactionKind TransactionKind => TransactionKind.SameSession;

//        public SameSessionReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
//        {
//            _options = options;
//            _logger = logger;
//            _reverseHandler = reverseHandler;
//            _processServiceCall = processServiceCall;
//        }

//        public async Task<(bool isSucces, int from, int to)> GetSameSessionRange(string trxId, int samesessionFlowIndex)
//        {
//            var res = (false, 0, 0);
//            try
//            {
//                using (var dc = new TransactionsContext())
//                {
//                    var sameSessionTrxs = dc.SameSessionTransactions.Where(a => a.TransactionId == trxId).ToList();

//                    if (sameSessionTrxs != null && sameSessionTrxs.Any())
//                    {
//                        var sameSessionTrx = sameSessionTrxs.FirstOrDefault(a => a.SameSessionIndexes.Split(',')[1].ToSafeInt() + 1 == samesessionFlowIndex);

//                        if (sameSessionTrx == null)
//                            _logger.LogWarning("SameSession Trx range not found from SameSessionTrx");
//                        else
//                            res = (true, sameSessionTrx.SameSessionIndexes.Split(',')[0].ToSafeInt(), sameSessionTrx.SameSessionIndexes.Split(',')[1].ToSafeInt());

//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, ex.Message);
//            }

//            return res;
//        }

//        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
//        {
//            throw new NotImplementedException();
//        }

//        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, string token = null)
//        {
//            throw new NotImplementedException();
//        }

//    }
//}

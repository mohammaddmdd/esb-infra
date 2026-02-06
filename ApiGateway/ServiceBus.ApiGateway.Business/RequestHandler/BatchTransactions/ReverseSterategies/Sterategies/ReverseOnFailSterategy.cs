using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.QueueProvider.Models;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies.Sterategies
{
    public class ReverseOnFailSterategy : IBatchTransactionReverseSterategy
    {
        public ReverseOnFailSterategy()
        {
        }

         public async Task<FailedBatchResponse> CalcResponseForReverse(RequestResponseModel requestResponse, List<RequestContext> responses, IRequestManager requestManager, BatchRunningSterategy batchRunningSterategy)
        {
            var moduleApi = requestResponse.Module.RequestModuleApi;
            var result = new FailedBatchResponse();
            var responseList = responses.Select(a => ((RequestResponseModel)a.RequestResponse).ResponseBody.JsonDeserialize<ResultResponseModel>());

            List<string> successedCodes = null;
            if (requestResponse.StaticValues.Any(a => a.Key == "SuccessedCodes"))
                successedCodes = requestResponse.StaticValues["SuccessedCodes"].Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            else
                successedCodes = SystemSettings.RequestManagerOptions.GroupServiceAccpetRsCode.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            var failedResponses = responseList.Select((a, index) => new { Response = a, index })
                .Where(a => !successedCodes.Any(s => s == a.Response.RsCode.ToString())).ToList();

            if (failedResponses.Count() == 0)
            {
                result.ShouldReverseBatch = false;
                return result;
            }

            if (moduleApi.ReverseGroupConfig == 0)
            {
                result.ShouldReverseBatch = true;
                result.FailedRsCode = failedResponses.First().Response.RsCode;
                result.FailedMessage = failedResponses.First().Response.Message;
                result.ErrorList = failedResponses.First().Response.ErrorList;
            }
            else if (moduleApi.ReverseGroupConfig == 1 && failedResponses.Any(s => s.Response.RsCode == 804 || s.Response.RsCode == 805))
            {
                result.ShouldReverseBatch = true;
                result.FailedRsCode = failedResponses.First(s => s.Response.RsCode == 804 || s.Response.RsCode == 805).Response.RsCode;
                var message = await requestManager.GetResultMessageByRsCode(result.FailedRsCode);
                result.FailedMessage = message.FaMessage;
                result.ErrorList = failedResponses.First(s => s.Response.RsCode == 804 || s.Response.RsCode == 805).Response.ErrorList;
            }

            if (result.ShouldReverseBatch)
                batchRunningSterategy.FailedResponses = failedResponses.ToDictionary(a => a.index, a => new FailedBatchResponse
                {
                    FailedRsCode = a.Response.RsCode,
                    FailedMessage = a.Response.Message,
                    ErrorList = a.Response.ErrorList
                });

            return result;
        }

        public async Task ReverseAsync(ToProcess toProcess, List<string> transactionIds)
        {
            if (transactionIds.Count > 0)
            {
                var transactionCustoms = CreateReverseTransactions(toProcess, transactionIds);
                var message = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(transactionCustoms), QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions));
                var isSend = await toProcess.RequestManager.SendingRangeTrxToQueueAsync(message);
            }
        }


        #region private methods
        private CustomList<Transaction> CreateReverseTransactions(ToProcess toProcess, List<string> transactionIds)
        {
            var toReverseTransactions = new List<Transaction<ReverseTransactionModel>>();
            transactionIds.ForEach(transactionId => toReverseTransactions.Add(CreateTransactionWith(transactionId, toProcess)));

            var transactionCustoms = new CustomList<Transaction>();
            transactionCustoms.AddRange(toReverseTransactions);
            return transactionCustoms;
        }

        private Transaction<ReverseTransactionModel> CreateTransactionWith(string transactionId, ToProcess toProcess)
        {
            var requestResponse = (RequestResponseModel)toProcess.MainRequestContext.RequestResponse;
            var tranObject = new ReverseTransactionModel
            {
                EsbRequestZone = requestResponse.ExecutorZone,
                RequestUrl = requestResponse.RequestUrl,
                ModuleId = requestResponse.Module.Id,
                ModuleApiId = requestResponse.Module.RequestModuleApi.Id
            };

            return new Transaction<ReverseTransactionModel>(
            transactionId,
            requestResponse.Client.Id,
            tranObject,
            TransactionKind.Reverse);
        }
       
        #endregion
    }
}
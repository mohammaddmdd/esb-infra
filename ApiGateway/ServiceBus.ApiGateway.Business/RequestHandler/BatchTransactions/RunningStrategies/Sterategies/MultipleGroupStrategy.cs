using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies.Sterategies
{
    public class MultipleGroupStrategy : BatchRunningSterategy
    {
        private List<BatchRunningSterategy> _groups;
        private int processingIndex = 0;

        public MultipleGroupStrategy(List<BatchRunningSterategy> groups)
        {
            _groups = groups;
        }

        public override async Task SendRequestAndCollectResponses(ToProcess toProcess)
        {
            toProcess.Logger.LogInformation($"Multi Grp Batch Running.");

            for (; processingIndex < _groups.Count; processingIndex++)
            {
                await _groups[processingIndex].SendRequestAndCollectResponses(toProcess);
                Responses.AddRange(_groups[processingIndex].Responses);
                if (_groups[processingIndex].IsReversed)
                {
                    FailedResponse.ShouldReverseBatch = true;
                    FailedResponse.FailedRsCode = _groups[processingIndex].FailedResponse.FailedRsCode;
                    FailedResponse.FailedMessage = _groups[processingIndex].FailedResponse.FailedMessage;
                    FailedResponse.ErrorList = _groups[processingIndex].FailedResponse.ErrorList;
                    break;
                }
            }

            if (!FailedResponse.ShouldReverseBatch)
                return;

            for (int j = 0; j < processingIndex; j++)
                await toProcess.TransactionReverser.ReverseAsync(toProcess, _groups[j].TransactionIds);

            await SetResponsesAsFailed(toProcess);
        }

        protected override async Task SetResponsesAsFailed(ToProcess toProcess)
        {
            toProcess.Logger.LogInformation($"Set Responses As Failed, multyGroup.");
            var reversingResponse = await GetReversingResponse(toProcess);

            Responses = new List<RequestContext>();

            for (int j = 0; j < processingIndex; j++)
            {
                for (int i = 0; i < _groups[j].Responses.Count(); i++)
                {
                    ((RequestResponseModel)_groups[j].Responses[i].RequestResponse).EsbResponseMessage = reversingResponse;
                    ((RequestResponseModel)_groups[j].Responses[i].RequestResponse).ResponseBody = reversingResponse.Content;
                }
                Responses.AddRange(_groups[j].Responses);
            }

            Responses.AddRange(_groups[processingIndex].Responses);

            var failedCount = _groups.Sum(a => a.ToProcessItems.Count()) - Responses.Count();
            if (failedCount != 0)
                for (int i = 0; i < failedCount; i++)
                    Responses.Add(null);
        }
    }
}

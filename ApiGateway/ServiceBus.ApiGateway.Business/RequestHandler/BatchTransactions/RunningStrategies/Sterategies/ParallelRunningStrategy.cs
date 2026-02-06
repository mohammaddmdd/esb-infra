using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Serilog.Context;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;

namespace ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies
{
    public class ParallelRunningStrategy : BatchRunningSterategy
    {
        int _groupStartIndex;
        public ParallelRunningStrategy(object[] toProcessItems, int groupStartIndex = 0)
        {
            ToProcessItems = toProcessItems;
            _groupStartIndex = groupStartIndex;
        }

        public override async Task SendRequestAndCollectResponses(ToProcess toProcess)
        {
            toProcess.Logger.LogInformation($"Grp ParallelRunning.");
            List<Task> tasks = new List<Task>();
            
            for (var processIndex = 0; processIndex < ToProcessItems.Count(); processIndex++)
            {
                var requestContext = CreateRequestContext(toProcess.MainRequestContext, ToProcessItems[processIndex], processIndex + _groupStartIndex);
                Responses.Add(requestContext);
                using (LogContext.PushProperty("LoopIndex", $"_{processIndex + _groupStartIndex}"))
                    tasks.Add(SendParallelRequest(requestContext, toProcess));
            }

            await Task.WhenAll(tasks);

            foreach (var item in Responses)
            {
                CollectTids(item);
                var reqRes = (RequestResponseModel)item.RequestResponse;

                toProcess.MainRequestContext.BatchRequestModel.GlobalResponses
                    .Add(ResponseMessage.Set(reqRes.ResponseBody, reqRes.ContentType, item.Response.StatusCode, null));
            }
            

            FailedResponse = await toProcess.TransactionReverser
                .CalcResponseForReverse((RequestResponseModel)toProcess.MainRequestContext.RequestResponse, Responses, toProcess.RequestManager, this);

            if (FailedResponse.ShouldReverseBatch)
            {
                await toProcess.TransactionReverser.ReverseAsync(toProcess, TransactionIds);
                await SetResponsesAsFailed(toProcess);
                IsReversed = true;
                return;
            }
        }

        protected override async Task SetResponsesAsFailed(ToProcess toProcess)
        {
            toProcess.Logger.LogInformation($"Set Responses As Failed, ParallelStrategy.");

            var reversingResponse = await GetReversingResponse(toProcess);
            for (var i = 0; i < ToProcessItems.Count(); i++)
                if (!FailedResponses.ContainsKey(i))
                {
                    ((RequestResponseModel)Responses[i].RequestResponse).EsbResponseMessage = reversingResponse;
                    ((RequestResponseModel)Responses[i].RequestResponse).ResponseBody = reversingResponse.Content;
                }
        }
    }
}


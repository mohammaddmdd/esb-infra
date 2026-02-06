using System.Collections.Generic;
using Serilog.Context;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies
{
    public class SequentialRunningStrategy : BatchRunningSterategy
    {
        private int processIndex = 0;
        int _groupStartIndex;

        public SequentialRunningStrategy(object[] toProcessItems, int groupStartIndex = 0)
        {
            ToProcessItems = toProcessItems;
            _groupStartIndex = groupStartIndex;
        }

        public override async Task SendRequestAndCollectResponses(ToProcess toProcess)
        {
            var logState = (toProcess.MainRequestContext?.RequestResponse as RequestResponseModel)?.Module?.RequestModuleApi?.LogState;
            toProcess.Logger.LogWithState("Sequential Running.", logState);

            for (; processIndex < ToProcessItems.Count(); processIndex++)
            {
                var requestContext = CreateRequestContext(toProcess.MainRequestContext, ToProcessItems[processIndex], processIndex + _groupStartIndex);

                using (LogContext.PushProperty("LoopIndex", $"_{processIndex + _groupStartIndex}"))
                    await SendRequest(requestContext, toProcess);

                Responses.Add(requestContext);

                FailedResponse = await toProcess.TransactionReverser.CalcResponseForReverse((RequestResponseModel)toProcess.MainRequestContext.RequestResponse,
                     new List<RequestContext> { requestContext }, toProcess.RequestManager, this);

                CollectTids(requestContext);

                var reqRes = (RequestResponseModel)requestContext.RequestResponse;
                toProcess.MainRequestContext.BatchRequestModel.GlobalResponses
                    .Add(ResponseMessage.Set(reqRes.ResponseBody, reqRes.ContentType, requestContext.Response.StatusCode, null));

                if (FailedResponse.ShouldReverseBatch)
                {
                    await toProcess.TransactionReverser.ReverseAsync(toProcess, TransactionIds);
                    await SetResponsesAsFailed(toProcess);
                    IsReversed = true;
                    return;
                }
            }
        }

        protected override async Task SetResponsesAsFailed(ToProcess toProcess)
        {
            toProcess.Logger.LogInformation($"Set Responses As Failed, SequentialStrategy.");

            var reversingResponse = await GetReversingResponse(toProcess);
            for (int i = 0; i < processIndex; i++)
            {
                ((RequestResponseModel)Responses[i].RequestResponse).EsbResponseMessage = reversingResponse;
                ((RequestResponseModel)Responses[i].RequestResponse).ResponseBody = reversingResponse.Content;
            }


            var failedResponse = await GetFailedResponse(toProcess);
            for (int i = processIndex + 1; i < ToProcessItems.Count(); i++)
                Responses.Add(new RequestContext()
                {
                    RequestResponse = new RequestResponseModel()
                    {
                        EsbResponseMessage = failedResponse,
                        ResponseBody = failedResponse.Content
                    }
                });
        }
    }
}

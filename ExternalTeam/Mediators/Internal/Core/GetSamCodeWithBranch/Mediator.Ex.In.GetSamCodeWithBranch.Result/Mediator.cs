using Mediator.Ex.In.GetSamCodeWithBranch.Result.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.In.GetSamCodeWithBranch.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var coreResponse = dispatcherMessage.GetExtraValue<string>("GetSamCodeWithBranchResponse");

                if (string.IsNullOrWhiteSpace(coreResponse))
                    throw new MediatorException("BodyResponseIsNull", 4129);

                var inputRequest = coreResponse.JsonDeserialize<InputRequest>();

                if (!inputRequest.IsSuccess || inputRequest?.ResultData == null || string.IsNullOrWhiteSpace(inputRequest.ResultData.SamCode))
                    throw new MediatorException("ErrorInGetSamCodeWithBranch", 4288);
                else
                {
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", coreResponse);
                    dispatcherMessage.IsPreMediationStep = true;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
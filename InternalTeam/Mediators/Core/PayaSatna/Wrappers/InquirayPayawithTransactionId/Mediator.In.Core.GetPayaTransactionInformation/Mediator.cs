using Mediator.In.Core.GetPayaTransactionInformation.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GetPayaTransactionInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                dispatcherMessage.DbRequest = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);

                logger.LogInformation(@$"CommandText is : {dispatcherMessage.DbRequest.CommandText}");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }



        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResultDataModel>>();

                if (response == null || !response.Any())
                {
                    var message = await requestManager.GetResultMessageByRsCode(1055);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var firstResult = response.FirstOrDefault();
                    if ((bool)firstResult.IsSuccess)
                    {
                        dispatcherMessage.SetExtraValue("TransactionCode", firstResult.TransactionCode);
                        dispatcherMessage.SetExtraValue("TransactionId", firstResult.TransactionId);
                        dispatcherMessage.SetExtraValue("EndToEndId", firstResult.EndToEndId);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1055);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        dispatcherMessage.FlowState = false;
                    }

                }

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

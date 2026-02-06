using Mediator.In.Core.SelfCallDigitalUnblockCustomerAccount.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.SelfCallDigitalUnblockCustomerAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                if (isPod)
                {
                    var inputRequestModel = dispatcherMessage.BodyBytes
                        .ConvertToString()
                        .JsonDeserialize<InputRequestModel>();

                    dispatcherMessage.SecondaryBodyBytes = new DigitalRequestModel(inputRequestModel)
                    .ToJson()
                    .ConvertToBytes();
                }
                else
                {
                    if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.In.Core.FullUnblockDepositWithoutAmountPhoenix"))
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.FullUnblockDepositWithoutAmountPhoenix");
                    else
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.UnBlockDepositAmountPhoenix");

                    dispatcherMessage.IsPreMediationStep = true;
                }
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
                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>()) ?? throw new MediatorException("Digital response is null", 0);
                dispatcherMessage.EndPointResponse = ResultModel.Create(response);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
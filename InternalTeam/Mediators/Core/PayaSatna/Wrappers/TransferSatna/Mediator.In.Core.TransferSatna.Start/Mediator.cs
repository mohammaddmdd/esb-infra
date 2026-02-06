using Mediator.In.Core.TransferSatna.Start.Models;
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
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferSatna.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.SetExtraValue("currency", inputRequestModel.Currency);

                if (dispatcherMessage.ApiOptions["BankName"].ToLower() == "pasargad")
                {
                    if (!string.IsNullOrWhiteSpace(inputRequestModel.UserId))
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.SelfCallCompleteSettlement");
                    }
                    if (!string.IsNullOrWhiteSpace(inputRequestModel.SourceDepNum))
                    {
                        if (inputRequestModel.SourceDepNum.Contains("."))
                        {
                            dispatcherMessage.SetExtraValue("depositNumber", inputRequestModel.SourceDepNum);
                        }
                        else
                        {
                            dispatcherMessage.SetExtraValue("iban", inputRequestModel.SourceDepNum);
                        }
                    }
                    dispatcherMessage.SetExtraValue("senderReturnDepositNumber", inputRequestModel.SenderReturnDepositNumber);
                }
                else
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.TransferSatnaRequest");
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
    }
}
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Core.CheckInputIsPod.Models;
using Mediator.In.Core.CheckInputIsPod.Validator;
using System.Collections.Generic;

namespace Mediator.In.Core.CheckInputIsPod
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                requestModel.CleanIban();
                if (string.IsNullOrWhiteSpace(requestModel.Iban) && string.IsNullOrWhiteSpace(requestModel.DepositNumber))
                {
                    var depositNumber = dispatcherMessage.GetExtraValue<string>("depositNumber");
                    if (!string.IsNullOrEmpty(depositNumber))
                    {
                        requestModel.DepositNumber = depositNumber;
                    }
                    else
                    {
                        requestModel.Iban = dispatcherMessage.GetExtraValue<string>("iban");
                    }
                }
                if (!dispatcherMessage.ApiOptions.GetValueOrDefault("Dgt-CoreChequePersistElectronicChequeBook-IgnoreTwoRequiredValidation", string.Empty).ToSafeBool())
                    await RequestValidator.ValidateRequest(requestManager, requestModel);
                RequestValidator.CheckBankNameAndSendRequest(dispatcherMessage, requestManager, requestModel, logger);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}

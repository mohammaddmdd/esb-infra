using Mediator.In.Core.GuaranteeFileListByCustomerNumber.Start.Models;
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

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();


                if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
                {
                    throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem>
                    {
                        new ErrorItem {Code = 3064, ParamName = "CustomerNumber"},
                        new ErrorItem {Code = 3064, ParamName = "NationalCode"},
                    });
                }

                if (inputRequestModel != null && string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && !string.IsNullOrEmpty(inputRequestModel.NationalCode))
                {
                    dispatcherMessage.SetExtraValue("NationalId", inputRequestModel.NationalCode);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetCustomerNumberByNationalId");
                }
                else
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GuaranteeFileListByCustomerNumber");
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
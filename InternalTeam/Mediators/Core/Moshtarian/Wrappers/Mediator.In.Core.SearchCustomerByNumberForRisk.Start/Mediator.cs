using Mediator.In.Core.SearchCustomerByNumberForRisk.Start.Models;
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

namespace Mediator.In.Core.SearchCustomerByNumberForRisk.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.IsPreMediationStep = true;
                bool useInStep = true;
                dispatcherMessage.SetExtraValue("useInStep", useInStep);

                if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
                {
                    dispatcherMessage.FlowState = false;
                    throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CustomerNumber || NationalCode" } });
                }

                if (!string.IsNullOrWhiteSpace(inputRequestModel.CustomerNumber))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.SearchCustomerByNumberForRisk");
                }
                if (!string.IsNullOrWhiteSpace(inputRequestModel.NationalCode))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.SearchCustomerByNationalCodeForRisk");
                }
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

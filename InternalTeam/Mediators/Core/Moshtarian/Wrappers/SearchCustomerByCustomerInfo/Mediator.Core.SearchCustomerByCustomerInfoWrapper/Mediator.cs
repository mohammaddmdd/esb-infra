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
using System.Collections.Generic;

namespace Mediator.Core.SearchCustomerByCustomerInfoWrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (string.IsNullOrEmpty(requestModel.CustomerNumber))
                {
                    if (string.IsNullOrEmpty(requestModel.NationalCode))
                    {
                        dispatcherMessage.FlowState = false;
                        throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> {
                            new ErrorItem{Code = 2941, ParamName = "CustomerNumber"},
                            new ErrorItem{Code = 2941, ParamName = "NationalCode"},
                        });
                    }

                    dispatcherMessage.SetExtraValue("NationalId", requestModel.NationalCode);
                }
                else
                {
                    dispatcherMessage.SetExtraValue("CustomerNumber", requestModel.CustomerNumber);
                    if (!string.IsNullOrEmpty(requestModel.NationalCode))
                    {
                        dispatcherMessage.SetExtraValue("NationalId", requestModel.NationalCode);
                        dispatcherMessage.SetExtraValue("NationalNumberMatching", true);
                    }
                    dispatcherMessage.MediatorIndex += 2;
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

using Mediator.In.Core.SearchCustomerAddress.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.SearchCustomerAddress.Start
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
                    var errorItems = new List<ErrorItem>()
                    {
                        new ErrorItem
                        {
                            Code = 3064, Desc = string.Empty, ParamName = $"CustomerNumber", ParamPath = $"CustomerNumber"
                        },
                        new ErrorItem
                        {
                            Code = 3064, Desc = string.Empty, ParamName = $"NationalCode", ParamPath = $"NationalCode"
                        }
                    };
                    if (errorItems.Any())
                    {
                        throw new MediatorException("Invalid input", 1038, errorItems);
                    }
                }

                if (!string.IsNullOrWhiteSpace(inputRequestModel.NationalCode))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.SearchRealCustomerByNationalCode");
                }
                else if (!string.IsNullOrWhiteSpace(inputRequestModel.CustomerNumber))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.SearchCustomerByNumber");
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
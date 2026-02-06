using Mediator.Core.GetCustomerDeposits.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Core.GetCustomerDeposits
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                if (string.IsNullOrEmpty(customerNumber))
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    customerNumber = inputRequest.CustomerNumber;
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, customerNumber, inputRequest);
                }
                else
                {
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, customerNumber);
                }
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InflowCatchException", exception);
                throw new MediatorException("InflowCatchException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerDepositsInfoVO>());

                string endpointResponse;
                if (deserializedResult is CustomerDepositsInfoVO)
                {
                    var result = deserializedResult as CustomerDepositsInfoVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    if (result.rsCode.ToLower() == "de_01")
                    {
                        endpointResponse = ResultModel.Set(message, result.DepositInfoVOs.DepositInfoLightVO);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(result.errorMessage))
                            message.FaMessage = result.errorMessage;
                        endpointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    if (!string.IsNullOrEmpty(result.errorMessage))
                        message.FaMessage = result.errorMessage;
                    endpointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutflowCatchException", exception);
                throw new MediatorException("OutflowCatchException", 0);
            }
        }
    }
}

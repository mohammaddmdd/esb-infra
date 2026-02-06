using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Core.GetCustomerAccountLightList.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Core.GetCustomerAccountLightList.Helpers;

namespace Mediator.Core.GetCustomerAccountLightList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.GetExtraValue<string>("GetCustomerAccountLightListRequest");
                if (string.IsNullOrEmpty(requestContent))
                    requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.InputValidation(inputRequestModel);
                dispatcherMessage.SetExtraValue("SimplifyMode",inputRequestModel.SimplifyMode);
                
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dynamic deserializedResult = null;
                bool simplifyMode = dispatcherMessage.GetExtraValue<bool>("SimplifyMode");

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerAccountsLightVO>());

                string endpointResponse;

                if (deserializedResult is CustomerAccountsLightVO responseModel)
                {
                    if (responseModel.RsCode.ToLower() == "de_01")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        if (simplifyMode)
                            endpointResponse = SimplifyResultModel.SetResultSimplify(message, responseModel);
                        else
                            endpointResponse = ResultModel.SetResult(message, responseModel);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.RsCode);
                        message.FaMessage = !string.IsNullOrEmpty(responseModel.ErrorMessage) ? responseModel.ErrorMessage : message.FaMessage;
                        endpointResponse = ResultModel.SetResult(message);
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    message.FaMessage = !string.IsNullOrEmpty(generalModel.errorMessage) ? generalModel.errorMessage : message.FaMessage;
                    endpointResponse = ResultModel.SetResult(message);
                }
                dispatcherMessage.SetExtraValue("GetCustomerAccountLightListResponse", endpointResponse);
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

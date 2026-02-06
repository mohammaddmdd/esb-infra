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
using Mediator.In.Core.AddOrUpdateSMSInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.AddOrUpdateSMSInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var transactionId = !string.IsNullOrEmpty(inputRequestModel.TransactionId) ? inputRequestModel.TransactionId : await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequestModel, dispatcherMessage, transactionId);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                //Message message;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositSmsInfoReturnVO>());

                string endpointResponse;

                if (deserializedResult is DepositSmsInfoReturnVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                    if (message.RsCode == 1)
                        endpointResponse = ResultModel.SetResult(message, responseModel);
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.rsCode);
                        message.FaMessage = !string.IsNullOrEmpty(responseModel.errorMessage) ? responseModel.errorMessage : message.FaMessage;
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


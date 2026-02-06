using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Core.CreateToGrantLoan.Models;
using Mediator.Core.CreateToGrantLoan.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Core.CreateToGrantLoan
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                await Validations.ValidateRequest(dispatcherMessage.Client, requestManager, request);
                await Validations.CheckTransactionIdFormat(dispatcherMessage, requestManager, request);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.GenerateXmlRequest(dispatcherMessage, logger, request, dispatcherMessage.Client.ApiKey);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
       {
            try
            {
                string endpointResponse;
                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                if (deserializedResult is List result)
                {
                    var firstRecord = result.SearchLoanFileVO?.FirstOrDefault();
                    var message = await requestManager.GetThirdPartyResultMessages("Core", firstRecord?.RsCode);
                    if (firstRecord?.RsCode?.ToLower() == "lo_98")
                        message = await requestManager.GetResultMessageByRsCode(0);
                    if (message.RsCode == 1)
                    {
                        endpointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, result);
                    }
                    else
                    {
                        var errorMsg = firstRecord?.ErrorMessage;
                        message.FaMessage = string.IsNullOrEmpty(errorMsg) ? message.FaMessage : errorMsg;
                        endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, result);
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    if (generalModel?.rsCode?.ToLower() == "lo_98")
                        message = await requestManager.GetResultMessageByRsCode(0);
                    message.FaMessage = string.IsNullOrEmpty(generalModel?.errorMessage) ? message.FaMessage : generalModel.errorMessage;
                    endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                dispatcherMessage.SetExtraValue("GetCustomerAccountLightListResponse", endpointResponse);
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, "OutFlowMediatorException");
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
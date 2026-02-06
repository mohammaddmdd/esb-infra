using Mediator.In.Core.UpdateIlcCreditService.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.UpdateIlcCreditService
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(inputRequest, dispatcherMessage);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledInflowException", ex);
                throw new MediatorException("UnhandeledInflowException", 0);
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
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());
                Message message;

                if (deserializedResult is ResponseModel responseModel)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.UpdateIlcCreditVO?.RsCode);
                    
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel?.UpdateIlcCreditVO?.CreditNumber);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(responseModel?.UpdateIlcCreditVO?.ErrorMessage) ? message.FaMessage : responseModel?.UpdateIlcCreditVO?.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(result.errorMessage) ? message.FaMessage : result.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandeledOutflowException", ex);
                throw new MediatorException("UnhandeledOutflowException", 0);
            }
        }
    }
}
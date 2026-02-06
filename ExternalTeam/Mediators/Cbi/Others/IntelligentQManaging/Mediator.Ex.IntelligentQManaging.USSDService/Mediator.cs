using Mediator.Ex.IntelligentQManaging.USSDService.Shared;
using Mediator.Ex.IntelligentQManaging.USSDService.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.IntelligentQManaging.USSDService
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();                
                dispatcherMessage.EndPointModel.EndPointUri = $"{dispatcherMessage.GetEndPoint()}/{inputRequest.PhoneNumber}_{inputRequest.Branch}";
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message,(int) RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull",(int)RsCodeType.UnknownError);
                
                var message = await requestManager.GetResultMessageByRsCode(response.Error == "0" ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError);
                    
                if (message.RsCode  == 0 && !string.IsNullOrWhiteSpace(response?.Error))
                    message.FaMessage = response?.Error;

                dispatcherMessage.EndPointResponse = Result.Set(message,message.RsCode==(int)RsCodeType.SuccessResult ? response:null).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            { 
                logger.MediatorOutFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message, (int) RsCodeType.UnknownError); 
            }
        }
    }
}

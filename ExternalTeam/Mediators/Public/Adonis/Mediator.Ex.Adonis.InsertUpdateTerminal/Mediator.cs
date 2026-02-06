using Mediator.Ex.Adonis.InsertUpdateTerminal.Models;
using Mediator.Ex.Adonis.InsertUpdateTerminal.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.Adonis.InsertUpdateTerminal
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                                                
                var body = dispatcherMessage.BodyBytes.ConvertToString();               
                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.Validate(body);
                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string result = dispatcherMessage.EndPointResponse?.JsonDeserialize<string>();                                
                var response = result?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("AdonisResponseIsNull", (int)RsCodeType.UnknownError);

                var message = response.StatusCode == 200 ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessages("Adonis", response?.StatusCode.ToString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Description))
                    message.FaMessage = response?.Description;

                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}

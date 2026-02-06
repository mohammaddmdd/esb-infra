using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Pol.UpsertCustomer.Helpers;
using Mediator.Pol.UpsertCustomer.Models;
using Mediator.Pol.UpsertCustomer.Shared;
using Microsoft.Extensions.Logging;
using System.Net;
//ESBEX-4160
namespace Mediator.Pol.UpsertCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);

                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = MediatorConst.TextPlainContentType;
            }
            catch (MediatorException me)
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
                var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", 1651);

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = Result.CreateSuccess(message, response.CustomerDTO).ToJson();
                else
                {
                    message.FaMessage = !string.IsNullOrWhiteSpace(response.Message) ? response.Message : message.FaMessage;
                    dispatcherMessage.EndPointResponse = Result.CreateFailed(message).ToJson();
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}

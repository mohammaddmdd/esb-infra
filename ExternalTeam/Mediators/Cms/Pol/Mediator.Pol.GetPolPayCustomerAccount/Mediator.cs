using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Pol.GetPolPayCustomerAccount.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Pol.GetPolPayCustomerAccount.Shared;
using Mediator.Pol.GetPolPayCustomerAccount.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

//ESBEX-4247
namespace Mediator.Pol.GetPolPayCustomerAccount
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
                var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", 1651);

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                if (message.RsCode == 1)
                {
                    if (response.CustomerAccountResponseList.AnyNotNull())
                        dispatcherMessage.EndPointResponse = Result.CreateSuccess(message, response).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral)).ToJson();
                }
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

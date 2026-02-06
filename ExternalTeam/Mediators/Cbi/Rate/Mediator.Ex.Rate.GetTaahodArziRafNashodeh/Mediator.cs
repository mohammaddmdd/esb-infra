using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Helpers;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX - 2859
namespace Mediator.Ex.Rate.GetTaahodArziRafNashodeh
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes?.ConvertToString()?.JsonDeserialize<InputRequest>();
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var outputRequest = OutputRequest.Set(inputRequest, username, password);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ApplicationText;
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("GetTaahodArziRafNashodeResponseIsEmpty", (int)RsCodeType.UnknownError);

                Message message = null;
                Result result;
                ReturnResult returnResponse = null;
                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>())?.Body;

                if (response == null)
                    throw new MediatorException("GetTaahodArziRafNashodeResponseIsNull", (int)RsCodeType.UnknownError);

                if (response.Fault != null)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    message.FaMessage = response.Fault.FaultString;
                }
                else
                {
                    returnResponse = response.TaahodArziRafNashodehListResponse?.ReturnResult;

                    if (returnResponse is null)
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                }

                result = Result.Create(message, returnResponse);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.ApplicationJson;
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
using Mediator.Dgt.Pod.SSO.VerifyEditedUser.Helpers;
using Mediator.Dgt.Pod.SSO.VerifyEditedUser.Models;
using Mediator.Dgt.Pod.SSO.VerifyEditedUser.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;
using System.Web;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.SSO.VerifyEditedUser;

/// <summary>
/// ESBDGT-775
/// سرویس تغییر شماره همراه با ارسال کد پیامک
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization, $"Bearer {dispatcherMessage.ApiOptions[Settings.PodSsoToken]}"},
                    { ConstVariables.AcceptLanguage, dispatcherMessage.ApiOptions[Settings.AcceptLanguage] }
                };

            HeadersHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
            dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{verifiable}", inputRequest.Verifiable.ToSafeString());
            dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
            dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            Response response = new Response();
            var message = new Message();
            if (dispatcherMessage.IsSuccessStatusCode)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            else
            {
                response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("VerifyEditedUserResponseIsNull", (int)RsCodeTypes.UnknownError);

                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());
            }

            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                message.FaMessage = response.ErrorDescription.ToSafeString();

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.ErrorDescription))
                message.FaMessage = response.ErrorDescription;

            dispatcherMessage.ResponseHeaders.TryGetValue(ConstVariables.XReferenceNumber, out var XReferenceNumber);
            dispatcherMessage.EndPointResponse = Result.Create(message, XReferenceNumber?.FirstOrDefault()).ToSafeJson();
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }
}

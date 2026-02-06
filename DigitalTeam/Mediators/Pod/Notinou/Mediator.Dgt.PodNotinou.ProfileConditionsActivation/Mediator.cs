using Mediator.Dgt.PodNotinou.ProfileConditionsActivation.Models;
using Mediator.Dgt.PodNotinou.ProfileConditionsActivation.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using HeaderHelper = Mediator.Dgt.PodNotinou.ProfileConditionsActivation.Helpers.HeadersHelper;

namespace Mediator.Dgt.PodNotinou.ProfileConditionsActivation
{
    /// <summary>
    /// ESBDGT-296,ESBDGT-430
    ///فعال سازی و غیرفعال سازی شروط پروفایل توسط کسب و کار
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.ApiToken, dispatcherMessage.ApiOptions[Settings.NotinouToken]},
                    { ConstVariables.Username, inputRequest.Username},
                    { ConstVariables.UserId, inputRequest.UserId?.ToSafeString()}
                };
                HeaderHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{active}", inputRequest.Active.ToSafeString());
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Patch;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ProfileConditionsActivationResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(response, message).ToSafeJson();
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
}

using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Helpers;
using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models;
using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Shared;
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

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk
{
    /// <summary>
    /// سرویس ثبت پروفایل ثانویه ایجاد پروفایل کاربر توسط کسب و کار به صورت دسته ای
    /// ESBDGT-199,ESBDGT-308/ESBDGT-403
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (!inputRequest.UserProfileHasAnyItem())
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.RequiredParameterIsNotEntered, ConstVariables.PropertyUserProfileRequest, ConstVariables.PropertyUserProfileRequest, null));

                if (inputRequest.UserProfileHasExceedMaxItem(dispatcherMessage.ApiOptions[Settings.UserProfileRequestMaxSize].ToSafeInt()))
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.PropertyUserProfileRequest, ConstVariables.PropertyUserProfileRequest, null));

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.NotinouToken, dispatcherMessage.ApiOptions[Settings.NotinouToken] },
                    { ConstVariables.Username, inputRequest.Username},
                    { ConstVariables.UserId, inputRequest.UserId?.ToSafeString()}
                };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, logger).UserProfileRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                    throw new MediatorException("AddUserProfileBulkResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.ErrorDescription))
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
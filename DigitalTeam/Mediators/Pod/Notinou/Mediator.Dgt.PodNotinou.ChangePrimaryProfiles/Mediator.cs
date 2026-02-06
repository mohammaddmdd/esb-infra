using Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Helpers;
using Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models;
using Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models.OutputRequestModel;
using Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Shared;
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

namespace Mediator.Dgt.PodNotinou.ChangePrimaryProfiles
{
    /// <summary>
    /// تغییر پروفایل اصلی متصل به یک پروفایل ثانویه مشترک
    /// ESBDGT-200,ESBDGT-312,ESBDGT-401
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (!inputRequest.PrimaryProfilesHasAnyItem())
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.RequiredParameterIsNotEntered, ConstVariables.PropertyPrimaryProfiles, ConstVariables.PropertyPrimaryProfiles, null));

                if (!inputRequest.HasExceedMaxItem(dispatcherMessage.ApiOptions[Settings.PrimaryProfilesMaxSize].ToSafeInt()))
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidDateFormats, ConstVariables.PropertyPrimaryProfiles, ConstVariables.PropertyPrimaryProfiles, null));

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.NotinouToken, dispatcherMessage.ApiOptions[Settings.NotinouToken] },
                    { ConstVariables.Username, inputRequest.Username},
                    { ConstVariables.UserId, inputRequest.UserId?.ToSafeString()},
                };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = inputRequest.PrimaryProfiles?.Select(OutputPrimaryProfiles.Create).ToList().ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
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
                    throw new MediatorException("ChangePrimaryProfilesResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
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

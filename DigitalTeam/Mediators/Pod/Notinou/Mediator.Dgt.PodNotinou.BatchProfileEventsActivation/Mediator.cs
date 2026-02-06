using Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Helpers;
using Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Models;
using Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Models.OutputRequestModels;
using Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Shared;
using Microsoft.Extensions.Logging;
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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodNotinou.BatchProfileEventsActivation
{
    /// <summary>
    /// فعال سازی یا غیرفعال سازی رویداد(ها) برای پروفایل های کاربر به صورت دسته ای
    /// ESBDGT-209,ESBDGT-323, ESBDGT-447
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (!inputRequest.HasAnyItem())
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.RequiredParameterIsNotEntered, ConstVariables.PropertyProfileEvents, ConstVariables.PropertyProfileEvents, null));

                if (inputRequest.HasExceedMaxItem(dispatcherMessage.ApiOptions[Settings.ProfileEventsMaxSize].ToSafeInt()))
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.PropertyProfileEvents, ConstVariables.PropertyProfileEvents, null));

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.KeyApiToken, dispatcherMessage.ApiOptions[Settings.ApiToken]},
                    { ConstVariables.Username, inputRequest.Username},
                    { ConstVariables.UserId, inputRequest.UserId?.ToSafeString()}
                };

                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = inputRequest.ProfileEvents?.Select(OutputProfileEvent.Create).ToList().ToSafeJson().ConvertToBytes();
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
                    throw new MediatorException("BatchProfileEventsActivationResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = new Message();
                message = dispatcherMessage.IsSuccessStatusCode ?
                          await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                          await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodNotinouSource, response.ErrorCode.ToSafeString());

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
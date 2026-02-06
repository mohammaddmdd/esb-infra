using Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models;
using Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models.OutPutRequestModels;
using Mediator.Dgt.PodNotinou.UpdateProfileContacts.Shared;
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
using HeaderHelper = Mediator.Dgt.PodNotinou.UpdateProfileContacts.Helper.HeadersHelper;

namespace Mediator.Dgt.PodNotinou.UpdateProfileContacts
{
    /// <summary>
    /// ESBDGT-207,ESBDGT-310,ESBDGT-436
    ///بروزرسانی اطلاعات ارتباطی پروفایل کاربر توسط کسب و کار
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
                    { ConstVariables.NotinouToken, dispatcherMessage.ApiOptions[Settings.NotinouToken] },
                    { ConstVariables.Username, inputRequest.Username},
                    { ConstVariables.UserId, inputRequest.UserId?.ToSafeString()}
                };
                HeaderHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.SecondaryBodyBytes = OutputRequestContactInfo.Create(inputRequest.ContactInfo).ToJson().ConvertToBytes();
                dispatcherMessage.EndPointModel.EndPointUri += $"/{inputRequest.ContactId}";
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);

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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("UpdateProfileContactsIsNull", (int)RsCodeType.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessages(ConstVariables.NotinouSourceV2, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}

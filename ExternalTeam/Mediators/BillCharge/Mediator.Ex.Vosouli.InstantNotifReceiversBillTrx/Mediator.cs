using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Shares;
using Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models;
using EsbHeaderHelper = Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Helpers.HeaderHelper;

//ESBEX-2561
namespace Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("BillChargeGetTokenIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var user = dispatcherMessage.ApiOptions[MediatorConst.User];
                var sender = dispatcherMessage.Client.CIFNickname;

                var guid = $"{Guid.NewGuid().ToString().Replace("-", "")}";
                var outputRequest = OutputRequest.Create(inputRequest, user, guid, sender);

                var headers = new Dictionary<string, string>
                {
                    { MediatorConst.Authorization, token }
                };
                EsbHeaderHelper.AddHeaders(dispatcherMessage, headers);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("VosouliResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("VosouliResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (!response.RsCode.HasValue)
                    throw new MediatorException("ResponseRsCodeIsNull", (int)RsCodeType.InvalidServerResponse);
                Result result;
                if (response.RsCode.Value == 0)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.CreateSuccess(message, response);
                }
                else
                {

                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.RsCode.Value.ToString());
                    if (!string.IsNullOrWhiteSpace(response.Error))
                        message.FaMessage = response.Error;

                    result = Result.CreateUnsuccess(message);

                }


                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

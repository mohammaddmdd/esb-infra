using System;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Stamp.BuyStamp.Helpers;
using Mediator.Ex.Stamp.BuyStamp.Models;
using Mediator.Ex.Stamp.BuyStamp.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-2860
//ESBEX-3339
namespace Mediator.Ex.Stamp.BuyStamp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var accessId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AccessId);
                var token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenValue);

                var trackingCode = new Random().Next(10000, 99999).ToSafeString();
                dispatcherMessage.SetExtraValue(MediatorConst.TrackingCodeKey , trackingCode);
                var outputRequest = OutputRequest.Create(inputRequest, accessId, trackingCode);

                CalculateHeader(dispatcherMessage, username, password, token);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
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
                if(string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("BuyStampResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>()??
                    throw new MediatorException("BuyStampResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;

                if (response.ApiGatewayStatusCode is null)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse); 

                else if ((int)response.ApiGatewayStatusCode == 0)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                else
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ApiGatewayStatusCode.ToSafeString());

                var trackingCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.TrackingCodeKey);
                dispatcherMessage.EndPointResponse = Result.Create(message, trackingCode, response).ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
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

        #region Private Methods

        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string username, string password, string token)
        {
            var gsbAuth = $"{username}:{password}";
            var headerKeyValues = new Dictionary<string, string>()
            {
                { MediatorConst.TokenKey,token},
                { MediatorConst.Authorization , $"{MediatorConst.Basic} {Convert.ToBase64String(gsbAuth.ConvertToBytes())}"},
                { MediatorConst.ContentTypeKey,MediatorConst.ContentTypeValue}
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValues);
        }
        #endregion
    }
}
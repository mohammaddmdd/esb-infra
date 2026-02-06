using Mediator.Ex.DaneshRefah.CreditInquiryAccount.Helpers;
using Mediator.Ex.DaneshRefah.CreditInquiryAccount.Shared;
using Mediator.Ex.DaneshRefah.CreditInquiryAccount.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

//ESBEX-3744
namespace Mediator.Ex.DaneshRefah.CreditInquiryAccount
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
                var uniqueNumber  = await cacheService.QueuePopAsync<long>(MediatorConst.SourceName);
                var sessionKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SessionKey);
                var channelCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ChannelCode);

                var outputRequest = OutputRequest.Create(inputRequest, username, password, uniqueNumber, channelCode, sessionKey);
                
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CalculateHeader(dispatcherMessage);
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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.creditInquiryAccountResponse?.@return?.creditInquiryAccountResponseServices ?? throw new MediatorException("DaneshRefahResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.status?.statusCode);
                var result = Result.Create(message, response);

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

        #region Private Methode

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var headers = new Dictionary<string, string>
            {
                { MediatorConst.SoapActionKey, dispatcherMessage.ApiOptions[MediatorConst.SoapAction] }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }        

        #endregion
    }
}
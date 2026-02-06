using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models;
using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Helpers;
using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Shared;
using Polly;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var authHeader = $"{dispatcherMessage.ApiOptions["IranTejaratHeaderUserName"]}:{dispatcherMessage.ApiOptions["IranTejaratHeaderPassword"]}";
                var basicAuth = $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}";

                var requestHeaders = new Dictionary<string, string>
                {
                    { "Authorization",basicAuth },
                    { "SOAPAction",dispatcherMessage.StaticValues["SoapAction"]}
                };

                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                var outputRequest = OutputRequest.Create(
                    dispatcherMessage.ApiOptions["IranTejaratXmlUserName"],
                    dispatcherMessage.ApiOptions["IranTejaratXmlPassword"],
                    inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml;charset=utf-8";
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
                    throw new MediatorException("IranTejaratResponseIsNull", (int)RsCodeType.UnknownError);

                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Envelope>())?.Body;

                if (response == null)
                    throw new MediatorException("IranTejaratResponseBodyIsNullAfterDeserialize", (int)RsCodeType.UnknownError);

                if (response.Fault != null)
                    throw new MediatorException("IranTejaratFaultResponseDeserialize", (int)RsCodeType.UnknownError);

                if (response?.GetSellDetailsBusinessSIResponse?.GetSellDetailsBusinessSIResult == null)
                    throw new MediatorException("IranTejaratResponseIsNullAfterDeserialize", (int)RsCodeType.UnknownError);

                var finalResponse = response.GetSellDetailsBusinessSIResponse.GetSellDetailsBusinessSIResult;

                var message = finalResponse.ResultCode == "0"
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages("IranTejarat", finalResponse?.ResultCode);

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(finalResponse?.ResultMessage))
                    message.FaMessage = finalResponse?.ResultMessage;

                var oldDateFormat = dispatcherMessage.StaticValues["ResponseDateTimeOldFormat"];
                var newDateFormat = dispatcherMessage.StaticValues["ResponseDateTimeNewFormat"];

                dispatcherMessage.EndPointResponse = Result.Create(
                    message,
                    finalResponse?.ObjList?.GetSellDetailsBusinessResponse,
                    oldDateFormat,
                    newDateFormat,
                    logger).ToJson();
                dispatcherMessage.ContentType = "application/json";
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

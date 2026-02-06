using Mediator.In.Cms.CardIssuanceInquiry.Models;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.In.Cms.CardIssuanceInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
                var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
                var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
                var publicKey = matchedItem.Groups[1].ToString();

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.GenerateQueryStringRequest(dispatcherMessage, publicKey, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardIssuanceInquiryResponseVO>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                }
                else
                {
                    if (!string.IsNullOrEmpty(responseModel.Message))
                        message.FaMessage = responseModel.Message;
                    if (responseModel.RsCode?.ToLower() == "invalidthirdpartytrx" && responseModel.InputData?.ToLower() == "transactionid")
                        message.RsCode = 1644;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }


    }
}
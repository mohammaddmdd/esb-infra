using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ipg.BlockCard.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;

namespace Mediator.Ipg.BlockCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<BlockCardRequest>();
                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                                <soap12:Body>
                                <BlockCard  xmlns=""http://gateway.fanap.co.ir/"">
                                <cardNumber>{requestItem.CardNumber}</cardNumber>
                                <pin2>{requestItem.Pin2}</pin2>
                                <cvv2>{requestItem.Cvv2}</cvv2>
                                <expireMonth>{requestItem.ExpireMonth}</expireMonth>
                                <clientIP>{requestItem.ClientIP}</clientIP>
                                <expireYear>{requestItem.ExpireYear}</expireYear>
                                <loadCard>0</loadCard>
                                <mTerminal>{requestItem.Terminal}</mTerminal>
                                </BlockCard >
                                </soap12:Body>
                                </soap12:Envelope>";

                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage messageContext, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = XmlHelper.CreateInstanceFromXml<BlockCardResult>(messageContext.EndPointResponse);
                var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                  await requestManager.GetResultMessageByTitle(response.Result);

                messageContext.EndPointResponse = new
                {
                    response.IsSuccess,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();

                messageContext.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

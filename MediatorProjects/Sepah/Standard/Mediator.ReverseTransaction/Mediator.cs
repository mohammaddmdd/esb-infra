using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.ReverseTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<ReverseInputType>();

                if (string.IsNullOrWhiteSpace(requestItem.TransactionId))
                    throw new MediatorException("Invalid transactionId", 1055);

                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                                  <soap12:Body>
                                    <ReverseTransactionsById xmlns=""http://gateway.fanap.co.ir/"">
                                      <transactionId>{requestItem.TransactionId}</transactionId>
                                    </ReverseTransactionsById>
                                  </soap12:Body>
                                </soap12:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var response = XmlHelper.CreateInstanceFromXml<ReverseTransactionsByIdResult>(dispatcherMessage.EndPointResponse);

            var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                await requestManager.GetResultMessageByTitle(response.Result);

            object result = new
            {
                response.IsSuccess,
                message.RsCode,
                Message = message.FaMessage,
                response.RefrenceNumber,
                response.SeqNumber,
                TransactionDate = response.TransDate
            };

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

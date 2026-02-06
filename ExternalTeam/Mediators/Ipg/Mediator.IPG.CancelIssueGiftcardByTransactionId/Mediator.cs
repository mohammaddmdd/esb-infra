using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.IPG.CancelIssueGiftcardByTransactionId.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.IPG.CancelIssueGiftcardByTransactionId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<RequestModel>();
                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                  <soap:Body>
                                    <CancelIssueGiftcardByOnlyTransactionId xmlns=""http://gateway.fanap.co.ir/"">
                                      <transactionId>{requestItem.TransactionId}</transactionId>
                                    </CancelIssueGiftcardByOnlyTransactionId>
                                  </soap:Body>
                                </soap:Envelope>";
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cancelIssueGiftCardResult = XmlHelper.CreateInstanceFromXml<CancelIssueGiftcardByOnlyTransactionIdResult>(dispatcherMessage.EndPointResponse, true);
                string result;
                if (cancelIssueGiftCardResult.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = SetSuccessResult(message.FaMessage, message.RsCode, cancelIssueGiftCardResult);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByTitle(cancelIssueGiftCardResult.Result);
                    result = SetUnSuccessResult(cancelIssueGiftCardResult.Message, message.RsCode);
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetUnSuccessResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }

        private string SetSuccessResult(string message, int rsCode, CancelIssueGiftcardByOnlyTransactionIdResult result)
        {
            DateTime dateTime = Convert.ToDateTime(result.TransDate);
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                SequenceNumber = result.SeqNumber,
                TransactionDate = dateTime.Date.GetShamsiDateString().AddSlashToDateString() + " " + dateTime.ToString("hh:mm:ss"),
                ReferenceNumber = result.RefrenceNumber
            }.ToJson();
        }
    }
}


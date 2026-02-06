using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.IPG.GetTextOnGiftCardList.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.IPG.GetTextOnGiftCardList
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
                                    <GetTextOnGiftCardList xmlns=""http://gateway.fanap.co.ir/"">
                                      <merchantCode>{requestItem.MerchantID}</merchantCode>
                                      <terminalCode>{requestItem.TerminalCode}</terminalCode>
                                    </GetTextOnGiftCardList>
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
                var textOnGiftCardListResult = XmlHelper.CreateInstanceFromXml<GetTextOnGiftCardListResult>(dispatcherMessage.EndPointResponse, true);
                string result;

                if (textOnGiftCardListResult.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = SetSuccessResult(message.FaMessage, message.RsCode, textOnGiftCardListResult);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByTitle(textOnGiftCardListResult.Result);
                    result = SetUnSuccessResult(textOnGiftCardListResult.Message, message.RsCode);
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
        private string SetSuccessResult(string message, int rsCode, GetTextOnGiftCardListResult result)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss"),
                ResultData = new
                {
                    ReferenceNumber = result.RefrenceNumber,
                    TextOnGiftCards = result.ObjArray.AnyType.Select(a => new
                    {
                        a.TextCode,
                        a.TextString
                    })
                }

            }.ToJson();
        }
    }
}


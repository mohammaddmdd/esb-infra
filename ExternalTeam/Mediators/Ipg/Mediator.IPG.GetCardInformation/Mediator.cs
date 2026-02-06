using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.GetCardInformation.Helper;
using System;

namespace Mediator.IPG.GetCardInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<Request>();

                if (!string.IsNullOrEmpty(dispatcherMessage.MediatorNamespace) && dispatcherMessage.MediatorNamespace.ToLower() == "Mediator.GetCardInformation.ValidateClient".ToLower())
                {
                    var shahkarResponse = dispatcherMessage.GetExtraValue<string>("ShahkarResponse");
                    // if shahkarResponse != null Shahkar Called
                    if (shahkarResponse != null && !shahkarResponse.Contains($@"""result"": ""OK."""))
                        throw new MediatorException("The information sent does not match", 1736);

                }

                //if (string.IsNullOrWhiteSpace(requestItem.MobileNumber) || (requestItem.MobileNumber != null && !requestItem.MobileNumber.StartsWith("98")))
                //    throw new MediatorException("Invalid data", 1674);

                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:gat=""http://gateway.fanap.co.ir/"">
                                       <soapenv:Header/>
                                       <soapenv:Body>
                                          <gat:GetCardInformation>
                                             <gat:merchantCode>{requestItem.MerchantCode}</gat:merchantCode>
                                             <gat:terminalCode>{requestItem.TerminalCode}</gat:terminalCode>
                                             <gat:cardnumber>{requestItem.SourceCardNumber}</gat:cardnumber>
                                             <gat:destinationCardNum>{requestItem.DestinationCardNum}</gat:destinationCardNum>
                                             <gat:language>{requestItem.Language}</gat:language>
                                             <gat:eMail>{requestItem.Email}</gat:eMail>
                                             <gat:clientIP>{requestItem.ClientIP}</gat:clientIP>
                                             <gat:terminal>{requestItem.Terminal}</gat:terminal>
                                             <gat:appName>{requestItem.AppName}</gat:appName>
                                             <gat:cardHolderMobileNo>{requestItem.CardHolderMobileNo}</gat:cardHolderMobileNo>
                                          </gat:GetCardInformation>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";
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
                var xmlElement = XElement.Parse(dispatcherMessage.EndPointResponse);
                var IsSuccess = xmlElement.GetXmlPropValue("IsSuccess").ToSafeBool();
                var RefrenceNumber = xmlElement.GetXmlPropValue("RefrenceNumber");
                var SeqNumber = xmlElement.GetXmlPropValue("SeqNumber");
                var TransDate = xmlElement.GetXmlPropValue("TransDate");
                var MessageResult = xmlElement.GetXmlPropValue("Message");
                var RecieverName = xmlElement.GetXmlPropValue("ResultData");
                var Result = xmlElement.GetXmlPropValue("Result");
                var Message = IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetResultMessageByTitle(Result);

                var result = IsSuccess ? (object)new
                {
                    IsSuccess,
                    Message.RsCode,
                    Message = Message.FaMessage,
                    //MessageResult,
                    RecieverName,
                    RefrenceNumber,
                    SeqNumber,
                    TransactioDate = TransDate,
                } : new
                {
                    IsSuccess,
                    Message.RsCode,
                    Message = Message.FaMessage,
                    //MessageResult
                };
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

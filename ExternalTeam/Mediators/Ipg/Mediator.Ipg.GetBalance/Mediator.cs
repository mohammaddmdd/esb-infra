using System;
using System.Text;
using System.Threading.Tasks;
using Mediator.Ipg.GetBalance.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ipg.GetBalance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<GetBalanceRequest>();

                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                                <soap12:Body>
                                <GetBalance xmlns=""http://gateway.fanap.co.ir/"">
                                <cardnumber>{requestItem.CardNumber}</cardnumber>
                                <pin2>{requestItem.Pin2}</pin2>
                                <cvv2>{requestItem.Cvv2}</cvv2>
                                <expireMonth>{requestItem.ExpireMonth}</expireMonth>
                                <expireYear>{requestItem.ExpireYear}</expireYear>
                                <eMail>{requestItem.Email}</eMail>
                                <clientIP>{requestItem.ClientIP}</clientIP>
                                <loadCard>0</loadCard>
                                <terminal>{requestItem.Terminal}</terminal>
                                <appName>{requestItem.AppName}</appName>
                                <cardHolderMobileNo>{requestItem.CardHolderMobileNo}</cardHolderMobileNo>
                                </GetBalance>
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
                var response = XmlHelper.CreateInstanceFromXml<GetBalanceResult>(messageContext.EndPointResponse);

                var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetResultMessageByTitle(response.Result);

                var result = response.IsSuccess ? (object)new
                {
                    response.IsSuccess,
                    message.RsCode,
                    Message = message.FaMessage,
                    response.RefrenceNumber,
                    response.SeqNumber,
                    response.TransDate,
                    ResultData = new
                    {
                        Available = response.ObjArray.anyType.Balances[0].BalanceAmount,
                        Ledger = response.ObjArray.anyType.Balances[1].BalanceAmount
                    }
                } : new
                {
                    response.IsSuccess,
                    message.RsCode,
                    Message = message.FaMessage
                };

                messageContext.EndPointResponse = result.ToJson();
                messageContext.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

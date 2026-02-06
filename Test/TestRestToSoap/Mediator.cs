using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace TestRestToSoap
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage messageContext, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string requestContents = "";
            try
            {
                logger.LogInformation("Try to create MediateInFlow for TestRestToSoap.");

                requestContents = Encoding.Default.GetString(messageContext.BodyBytes);

                var requestItem = requestContents.JsonDeserialize<GetBalanceRequest>();

                var requestXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>                                                                                                                                         " +
                                    "<soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\">    " +
                                    "<soap12:Body>                                                                                                                                                                  " +
                                    "<GetBalance xmlns=\"http://gateway.fanap.co.ir/\">                                                                                                                               " +
                                    $"<cardnumber>{requestItem.CardNumber}</cardnumber>                                                                                                                                      " +
                                    $"<pin2>{requestItem.Pin2}</pin2>                                                                                                                                                               " +
                                    $"<cvv2>{requestItem.Cvv2}</cvv2>                                                                                                                                                             " +
                                    $"<expireMonth>{requestItem.ExpireMonth}</expireMonth>                                                                                                                                                  " +
                                    $"<expireYear>{requestItem.ExpireYear}</expireYear>                                                                                                                                                    " +
                                    $"<eMail>{requestItem.Email}</eMail>                                                                                                                                                           " +
                                    $"<clientIP>{requestItem.ClientIP}</clientIP>                                                                                                                                                      " +
                                    $"<loadCard>{requestItem.LoadCard}</loadCard>                                                                                                                                                         " +
                                    $"<terminal>{requestItem.Terminal}</terminal>                                                                                                                                                  " +
                                    $"<appName>{requestItem.AppName}</appName>                                                                                                                                                      " +
                                    $"<cardHolderMobileNo>{requestItem.CardHolderMobileNo}</cardHolderMobileNo>                                                                                                                           " +
                                    "</GetBalance>                                                                                                                                                                  " +
                                    "</soap12:Body>                                                                                                                                                                 " +
                                    "</soap12:Envelope>";
               
                messageContext.BodyBytes = Encoding.ASCII.GetBytes(requestXml);

            }
            catch (Exception ex)
            {
                ex.Data.Add("requestContents", requestContents);
                logger.LogError(ex,"GetBalanceRequest failed.");
            }

            messageContext.ContentType = "text/xml";
        }

        public async Task MediateOutFlow(DispatcherMessage messageContext, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            object result;
            try
            {
                var response = XmlHelper.CreateInstanceFromXml<GetBalanceResult>(messageContext.EndPointResponse);
                var message = await requestManager.GetResultMessageByTitle(response.Result);
                result = response.IsSuccess
                    ? (object)new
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
                    }
                    : new
                    {
                        response.IsSuccess,
                        Message = message.FaMessage,
                        message.RsCode
                    };
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                result = new
                {
                    IsSuccess = false,
                    Message = message.FaMessage,
                    message.RsCode
                };
                ex.Data.Add("EndPointResponse", messageContext.EndPointResponse);
                logger.LogError(ex, "GetBalanceResponse failed.");
            }

            messageContext.EndPointResponse = result.ToJson();
            messageContext.ContentType = "application/json";
        }
    }
}

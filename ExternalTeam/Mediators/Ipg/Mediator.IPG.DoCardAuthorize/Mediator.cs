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
using Mediator.IPG.DoCardAuthorize.Helper;
using System;

namespace Mediator.IPG.DoCardAuthorize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                Request request;

                var verifyShetabCardRequest = dispatcherMessage.GetExtraValue<string>("VerifyShetabCardRequest");

                if (!string.IsNullOrEmpty(verifyShetabCardRequest))
                {
                    request = verifyShetabCardRequest.JsonDeserialize<Request>();
                    dispatcherMessage.RequestHeaders.Clear();
                }
                else
                {
                    request = requestContents.JsonDeserialize<Request>();
                }


                if (request.ExpYear.ToString().Length > 2 || request.ExpMonth <= 0 || request.ExpMonth > 12)
                {
                    var result = new
                    {
                        IsSuccess = false,
                        Message = "اطلاعات ورودي اشتباه مي باشد.",
                        RsCode = 1038
                    };

                    dispatcherMessage.EndPointResponse = result.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                    if (!string.IsNullOrEmpty(verifyShetabCardRequest))
                    {
                        dispatcherMessage.SetExtraValue("DoCardAuthorizeResult", dispatcherMessage.EndPointResponse);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    return;
                }


                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                  <soap:Body>
                    <DoCardAuthorize xmlns=""http://gateway.fanap.co.ir/"">
                      <cardNumber>{request.CardNumber}</cardNumber>
                      <pin2>{request.Pin2}</pin2>
                      <cvv2>{request.Cvv2}</cvv2>
                      <expYear>{request.ExpYear}</expYear>
                      <expMonth>{request.ExpMonth}</expMonth>
                      <email>{request.Email}</email>
                      <clientIp>{request.ClientIp}</clientIp>
                      <terminal>{request.Terminal}</terminal>
                      <appName>{request.AppName}</appName>
                    </DoCardAuthorize>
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
                var xmlElement = XElement.Parse(dispatcherMessage.EndPointResponse);
                var isSuccess = xmlElement.GetXmlPropValue("IsSuccess").ToSafeBool();
                var resultProp = xmlElement.GetXmlPropValue("Result");
                resultProp = resultProp == "NotSend" ? "NoResponse" : resultProp;
                var message = isSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetResultMessageByTitle(resultProp);

                var result = new
                {
                    IsSuccess = isSuccess,
                    message.RsCode,
                    Message = message.FaMessage,
                };

                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";
                if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("VerifyShetabCardRequest")))
                    dispatcherMessage.SetExtraValue("DoCardAuthorizeResult", dispatcherMessage.EndPointResponse);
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

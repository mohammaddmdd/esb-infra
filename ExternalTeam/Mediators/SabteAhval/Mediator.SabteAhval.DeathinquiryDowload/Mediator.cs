using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Linq;

namespace Mediator.SabteAhval.DeathinquiryDownload
{
   public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlRequest = $@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
                                <Body>
                                <download xmlns='http://web'>
                                <string>{dispatcherMessage.ApiOptions["SabteAhvalDeathUserName"]}</string>
                                <string0>{dispatcherMessage.ApiOptions["SabteAhvalDeathPassword"]}</string0>
                                </download>
                                </Body>
                                </Envelope>";

            var hasAuthorization = dispatcherMessage.RequestHeaders.Any(q => q.Key == "Authorization");

            if (!hasAuthorization)
            {
                var authUsername = dispatcherMessage.ApiOptions["SabteAhvalDeathAuthUserName"];
                var authPassword = dispatcherMessage.ApiOptions["SabteAhvalDeathAuthPassword"];
                var auth = $"{authUsername}:{authPassword}";
                var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));
                dispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>
                {
                    { "Authorization", new[] { authHeader } }
                };
            }

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(xmlRequest);
            dispatcherMessage.ContentType = "text/xml";
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                var body = xmlDoc.GetElementsByTagName("body");//("response");
                var dataResponse = xmlDoc.GetElementsByTagName("data");
                var indexRespnse = xmlDoc.GetElementsByTagName("index");
                var fileNameResponse = xmlDoc.GetElementsByTagName("filename"); 


                if (!string.IsNullOrEmpty(dataResponse.Item(0).InnerText))
                {

                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new ResultResponse
                    {
                        Issucces = true,
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new DataModel
                        {
                            Index = Convert.ToInt32(indexRespnse.Item(0).InnerText),
                            Filename = fileNameResponse.Item(0).InnerText,
                            Data = dataResponse.Item(0).InnerText                        },
                    }.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);

                    dispatcherMessage.EndPointResponse = new ResultResponse
                    {
                        Issucces = false,
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        ResultData = null
                    }.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (Exception ex)
            {

                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new ResultResponse
                {
                    Issucces = false,
                    RsCode = message.RsCode,
                    Message = message.FaMessage
                }.ToJson();

            }
        }
    }
}

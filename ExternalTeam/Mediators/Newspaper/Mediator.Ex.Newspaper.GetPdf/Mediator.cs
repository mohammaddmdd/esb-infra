using Mediator.Ex.Newspaper.GetPdf.Helpers;
using Mediator.Ex.Newspaper.GetPdf.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Xml;

//ESBEX-3771
namespace Mediator.Ex.Newspaper.GetPdf
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                var newsUsername = CommonHelper.GetConfig(dispatcherMessage, "NewsUsername");
                var newsPassword = CommonHelper.GetConfig(dispatcherMessage, "NewsPassword");

                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<InputRequest>();

                var requestData = $@"<userid>{newsUsername}</userid>
                                    <password>{newsPassword}</password>
                                    <action>GetPDF</action>
                                    <body>
                                        <nid>{requestItem.NationalID}</nid>
                                        <code>{requestItem.Code}</code>
                                    </body>";

                var xmlBody = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                            <soap:Header/>
                            <soap:Body>
                                <tem:XmsRequest>
                                    <tem:requestData>
                                        <![CDATA[<request version=""1.0"">{requestData}</request>]]>
                                    </tem:requestData>
                                </tem:XmsRequest>
                            </soap:Body>
                        </soap:Envelope>";
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(xmlBody);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
               /* if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("GetPdfResponseIsNull", 0);
               */
                if (dispatcherMessage.StaticValues.TryGetValue("useSimulation", out var useSimulation) && !string.IsNullOrEmpty(useSimulation) && useSimulation.ToSafeBool())
                {
                    var response = "ZmdkZmdmZGdkZmdmZGdkZmdmZGdkZmZnZmdmZ3ZuYnZuc2RmbGttO2xtNTg3ODc2NTg0NTc5OA==";


                    var message = await requestManager.GetResultMessageByRsCode(1);
                    var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                    var requestItem = requestContents.JsonDeserialize<InputRequest>();
                    var result = Result.Create(message, response, requestItem.NationalID, requestItem.Code);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse.Replace("&lt;", "<").Replace("&gt;", ">");
                    var xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                    var body = xmlDoc.GetElementsByTagName("body");
                    var codeElement = xmlDoc.GetElementsByTagName("code");
                    var resultCode = "";
                    if (codeElement.Count > 0)
                        resultCode = codeElement.Item(0).InnerText;
                    var response = string.Empty;
                    if (body.Count > 0)
                        response = body[0].InnerText;


                    var rsCode = resultCode == "ok" ? 1 : 0;
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);

                    var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                    var requestItem = requestContents.JsonDeserialize<InputRequest>();
                    var result = Result.Create(message, response, requestItem.NationalID, requestItem.Code);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
                }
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


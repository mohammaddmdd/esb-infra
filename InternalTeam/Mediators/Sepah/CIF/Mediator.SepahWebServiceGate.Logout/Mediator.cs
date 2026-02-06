using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.SepahWebServiceGate.Logout
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bodyBytes = dispatcherMessage.BodyBytes;
                MemoryStream stream = new MemoryStream(bodyBytes);
                var element = XElement.Load(stream);
                var sessionId = element.Descendants().Single(n => n.Name == "arg0").Value;
                await requestManager.RemoveCIFSessionId(sessionId);
                var logoutResponseString = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                          <S:Header>
                                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk3MTAwNS4xMDAwAAA=</WorkContext>
                                          </S:Header>
                                          <S:Body>
                                            <ns0:logoutResponse xmlns:ns0=""http://ws.sepah.com/"">
                                              <return>{sessionId}</return>
                                            </ns0:logoutResponse>
                                          </S:Body>
                                        </S:Envelope>";
                dispatcherMessage.EndPointResponse = logoutResponseString;
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.IsSuccessStatusCode = true;

            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        private static string FillFailedTemplateResult(Message message)
        {
            var failedXml = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                        <S:Header>
                                         <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                                        </S:Header>
                                    <S:Body>;
                                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                            <faultcode>ns0:Server</faultcode>
                                            <faultstring>com.sepah.entities.model.GateException</faultstring>
                                            <detail>
                                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                            <description>{message.FaMessage}</description>
                                            <errorCode>UNSUCCESSFUL</errorCode>
                                        </ns0:GateException>
                                     </detail>
                                     </ns0:Fault>
                                    </S:Body>
                                   </S:Envelope>";
            return failedXml;
        }

    }
}

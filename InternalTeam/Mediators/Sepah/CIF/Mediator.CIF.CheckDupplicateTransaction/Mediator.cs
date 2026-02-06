using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.CIF.CheckDupplicateTransaction
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var requestItem = new Request(xmlElement);

                if (!requestItem.IsValid())
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var transactionId = dispatcherMessage.ClientId + "-" + requestItem.OrderId;
                var (isSuccess, _) = await requestManager.InsertNonEsbTransactionId(transactionId);
                if (!isSuccess)
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                     <S:Header>
                                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                                     </S:Header>
                                     <S:Body>
                                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                           <faultcode>ns0:Server</faultcode>
                                           <faultstring>com.sepah.entities.model.GateException</faultstring>
                                           <detail>
                                              <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                                 <description>کد مرجع تراکنش تکراری می باشد</description>
                                                 <errorCode>DUPLICATE_ORDER_ID_ERROR</errorCode>
                                              </ns0:GateException>
                                           </detail>
                                        </ns0:Fault>
                                     </S:Body>
                                </S:Envelope>";
                }
                else
                    dispatcherMessage.IsPreMediationStep = true;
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
                dispatcherMessage.EndPointResponse = GetBadResponseString(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
            }
        }

        private static string GetBadResponseString(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>com.sepah.entities.model.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{message}</description>
                                       <errorCode>UNSUCCESSFUL</errorCode>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }
    }
}

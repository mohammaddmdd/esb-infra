using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CIF.ChangeEsbPass
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var sessionId = xmlElement.GetXmlPropValue("arg0");
                var oldPassword = xmlElement.GetXmlPropValue("arg1");
                var newPassword = xmlElement.GetXmlPropValue("arg2");

                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                }
                else
                {
                    //var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
                    var changePassRes = await requestManager.UpdateClientPassword(dispatcherMessage.Client.Id, sessionId, oldPassword, newPassword);
                    if (!changePassRes.IsSuccess)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(changePassRes.rsCode);
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <S:Header>
                         <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MjAuODg5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                    </S:Header>
                    <S:Body>
                         <ns0:changeCustomerGatePasswordResponse xmlns:ns0=""http://ws.sepah.com/"">
                            <return>
                                <errorCode>SUCCESSFUL</errorCode>
                            </return>
                         </ns0:changeCustomerGatePasswordResponse>
                    </S:Body>
                    </S:Envelope>";
                    }
                    dispatcherMessage.ContentType = "text/xml";
                }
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
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
            }
        }

        private static bool IsBadRequest(XContainer model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2")) ||
                    model.GetXmlPropValue("arg2") == model.GetXmlPropValue("arg1");
        }

        private string FillFailedTemplateResult(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                      <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MDUyNi4xMDAwAAA=</WorkContext>
                      </S:Header>
                      <S:Body>
                            <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                <faultcode>ns0:Server</faultcode>
                                <faultstring>com.sepah.entities.model.GateException</faultstring>
                                <detail>
                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                <description>{message}</description>
                                <errorCode>INVALID_PASSWORD</errorCode>
                                </ns0:GateException>
                                </detail>
                            </ns0:Fault>
                        </S:Body>
                     </S:Envelope>";
        }
    }
}

using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.SepahWebServiceGate.Login
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try { 
            //var client = await requestManager.GetClientByApiKeyAsync(dispatcherMessage.ApiKey);
            var sessionId = Guid.NewGuid().ToString();
            await requestManager.AddCIFSessionId(sessionId, dispatcherMessage.Client);

            //var client = await cacheService.GetClientAsync(dispatcherMessage.ApiKey);

            var sepahCustomerString = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                      <S:Header>
                                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA4MTIuODYyABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIwOS41NDYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                                      </S:Header>
                                      <S:Body>
                                        <ns0:loginResponse xmlns:ns0=""http://ws.sepah.com/"">
                                          <return>
                                            <CId>{dispatcherMessage.Client.CIFNickname}</CId>
                                            <address></address>
                                            <approverDate>20160721</approverDate>
                                            <approverType>SABTASNAD</approverType>
                                            <confirmList>
                                              <code>0</code>
                                              <description>رمز ثابت</description>
                                              <name>Static</name>
                                            </confirmList>
                                            <confirmList>
                                              <code>2</code>
                                              <description>پیامک</description>
                                              <name>SMS</name>
                                            </confirmList>
                                            <confirmList>
                                              <code>4</code>
                                              <description>دستگاه رمز ساز</description>
                                              <name>OTP</name>
                                            </confirmList>
                                            <customerGateList>
                                             <dateChangePassword>13990101</dateChangePassword>
                                              <dateCreate>13950826</dateCreate>
                                              <gate>
                                                <code>5</code>
                                                <latinName>INTERANET</latinName>
                                                <name>اینترانت</name>
                                              </gate>
                                              <lockPasswordWrong>false</lockPasswordWrong>
                                              <nickname>{dispatcherMessage.Client.CIFNickname}</nickname>
                                              <status>true</status>
                                              <timeChangePassword>0</timeChangePassword>
                                            </customerGateList>
                                            <customerType>LegalCustomer</customerType>
                                            <dateChangePassword>null</dateChangePassword>
                                            <dateCreate>105802</dateCreate>
                                            <fCustId>21329987</fCustId>
                                            <nameDescPe></nameDescPe>
                                            <nationalId>0</nationalId>
                                            <postCode>0</postCode>
                                            <registerNumber>0</registerNumber>
                                            <residency>0</residency>
                                            <sessionId>{sessionId}</sessionId>
                                            <timeCreate>105802</timeCreate>
                                            <validateCustomer>VALID</validateCustomer>
                                          </return>
                                        </ns0:loginResponse>
                                      </S:Body>
                                    </S:Envelope>";
            dispatcherMessage.EndPointResponse = sepahCustomerString;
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
                                    <S:Body>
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

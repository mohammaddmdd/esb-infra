using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CIF.IsValidAuthenticate
{
    public class Meditor : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;

                var requeststr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;
                dispatcherMessage.SetExtraValue("MainRequest", requestContent);

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
                var element = XElement.Load(stream);

                var customerNumber = dispatcherMessage.Client.CIFNickname;
                string passArg = "arg1";
                var mainMediator = dispatcherMessage.MediatorNamespaces.FirstOrDefault(x => x != "Mediator.CIF.IsValidAuthenticate" && x != "Mediator.CIF.IsValidAccountNumber");


                if (!string.IsNullOrEmpty(mainMediator))
                {
                    switch (mainMediator)
                    {
                        case "Mediator.CIF.TransferSepahAccount":
                            passArg = "arg1";
                            break;
                        case "Mediator.CIF.PayaTransferMoney":
                            passArg = "arg1";
                            break;
                        case "Mediator.CIF.SatnaTransferWithDubing":
                            passArg = "arg2";
                            break;
                        case "Mediator.CIF.TransferByPayaWithDubbing":
                            passArg = "arg2";
                            break;
                        case "Mediator.CIF.TransferInternalSepahAccountsWithDubbing":
                            passArg = "arg2";
                            break;
                        case "Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.Start":
                            passArg = "arg2";
                            break;
                        case "Mediator.CIF.TransferSatna":
                            passArg = "arg1";
                            break;
                        default:
                            passArg = "arg1";
                            break;
                    }
                }

                string password = element.Descendants().Single(n => n.Name == passArg).Value;
                password = SystemSettings.RequestManagerOptions.EnableSHA1OnPassword ? Cryptography.ToSHA1(password) : password;

                if (string.IsNullOrWhiteSpace(dispatcherMessage.Client.CIFNickname) || string.IsNullOrWhiteSpace(password) || dispatcherMessage.Client.CIFNickname != customerNumber || dispatcherMessage.Client.CIFStaticPassword != password)
                {
                    dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>general.exceptions.GlobalException</faultstring>
                                 <detail>
                                    <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>نام کاربری یا رمز عبور اشتباه می‌باشد</description>
                                       <errorCode>UNSUCCESSFUL</errorCode>
                                       <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                       <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                                       <exceptionType/>
                                       <refId/>
                                    </ns0:GlobalException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";

                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.SetExtraValue("IsValidAuthenticate", false.ToString());
                }
                else
                    dispatcherMessage.SetExtraValue("IsValidAuthenticate", true.ToString());

                dispatcherMessage.IsPreMediationStep = true;

                //Old Version
                //public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
                //{
                //    var mediatorOptions = dispatcherMessage.ApiOptions;

                //    var requeststr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                //    var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;

                //    var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
                //    var element = XElement.Load(stream);

                //    var customerNumber = dispatcherMessage.Client.CIFNickname;
                //    string passArg = "arg1";
                //    var mainMediator = dispatcherMessage.MediatorNamespaces.FirstOrDefault(x => x != "Mediator.CIF.IsValidAuthenticate" && x != "Mediator.CIF.IsValidAccountNumber");


                //    if (!string.IsNullOrEmpty(mainMediator))
                //    {
                //        switch (mainMediator)
                //        {
                //            case "Mediator.CIF.TransferSepahAccount":
                //                passArg = "arg1";
                //                break;
                //            case "Mediator.CIF.PayaTransferMoney":
                //                passArg = "arg1";
                //                break;
                //            case "Mediator.CIF.SatnaTransferWithDubing":
                //                passArg = "arg2";
                //                break;
                //            case "Mediator.CIF.TransferByPayaWithDubbing":
                //                passArg = "arg2";
                //                break;
                //            case "Mediator.CIF.TransferInternalSepahAccountsWithDubbing":
                //                passArg = "arg2";
                //                break;
                //            case "Mediator.CIF.TransferSatna":
                //                passArg = "arg1";
                //                break;
                //            default:
                //                passArg = "arg1";
                //                break;
                //        }
                //    }

                //    string password = element.Descendants().Single(n => n.Name == passArg).Value;

                //    //var body = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                //    //        <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                //    //          <soap:Header>
                //    //          </soap:Header>
                //    //          <soap:Body>
                //    //            <AuthenticateByCustomerNumber xmlns=""http://baker.org/"">
                //    //              <customerNumber>{sourceAccNum}</customerNumber>
                //    //              <password>{password}</password>
                //    //            </AuthenticateByDepositNumber>
                //    //          </soap:Body>
                //    //        </soap:Envelope>";

                //    var body = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                //                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                //                      <soap:Header>
                //                      </soap:Header>
                //                      <soap:Body>
                //                        <AuthenticateByCustomerNumber xmlns=""http://baker.org/"">
                //                          <customerNumber>{customerNumber}</customerNumber>
                //                          <password>{password}</password>
                //                        </AuthenticateByCustomerNumber>
                //                      </soap:Body>
                //                    </soap:Envelope>";
                //    dispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(body);
                //    dispatcherMessage.ContentType = "text/xml";//"application/x-www-form-urlencoded";
                //    dispatcherMessage.EndPointModel.EndPointUri = mediatorOptions["BakerServiceUrl"];
                //    dispatcherMessage.EndPointModel.MethodName = "";
                //    dispatcherMessage.RequestHeaders.Clear();

                //    dispatcherMessage.SetExtraValue("MainRequest", requestContent);
                //}

                //public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
                //{
                //    (bool IsSuccess, string Content) result = (false, string.Empty);
                //    var endPointResponse = dispatcherMessage.EndPointResponse;
                //    dispatcherMessage.GetExtraValue<string>("AccountNumber");

                //    var model = await endPointResponse.XmlDeserialize<ResponseCustomerModel>();
                //    result.IsSuccess = model.Body.AuthenticateByCustomerNumberResponse.AuthenticateByCustomerNumberResult.ResultCode == "Success";
                //    dispatcherMessage.EndPointResponse = new
                //    {
                //        result.IsSuccess,
                //        ResultData = model.Body.AuthenticateByCustomerNumberResponse.AuthenticateByCustomerNumberResult,
                //    }.ToJson();

                //    if (!result.IsSuccess)
                //    {
                //        dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                //                   <S:Header>
                //                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                //                   </S:Header>
                //                   <S:Body>
                //                      <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                //                         <faultcode>ns0:Server</faultcode>
                //                         <faultstring>general.exceptions.GlobalException</faultstring>
                //                         <detail>
                //                            <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                //                               <description>{model.Body.AuthenticateByCustomerNumberResponse.AuthenticateByCustomerNumberResult.Message}</description>
                //                               <errorCode>UNSUCCESSFUL</errorCode>
                //                               <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                //                               <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                //                               <exceptionType/>
                //                               <refId/>
                //                            </ns0:GlobalException>
                //                         </detail>
                //                      </ns0:Fault>
                //                   </S:Body>
                //                </S:Envelope>";
                //        dispatcherMessage.FlowState = false;
                //    }


                //    dispatcherMessage.SetExtraValue("IsValidAuthenticate", result.IsSuccess.ToString());

                //}
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledInFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.FlowState = false;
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
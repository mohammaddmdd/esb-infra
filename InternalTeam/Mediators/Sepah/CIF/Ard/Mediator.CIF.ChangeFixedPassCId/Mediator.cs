using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.CIF.ChangeFixedPassCId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    var oldPass = xmlElement.GetXmlPropValue("arg1");
                    var newPass = xmlElement.GetXmlPropValue("arg2");
                    var cifNickname = dispatcherMessage.Client.CIFNickname;

                    var changePasswordResponse = await requestManager.ChangeClientCifPassword(dispatcherMessage.Client, cifNickname, oldPass, newPass);

                    string result = String.Empty;
                    if (changePasswordResponse)
                    {
                        result = FillSuccessTemplateResult();
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1123);
                        result = FillFailedTemplateResult(message);
                    }

                    dispatcherMessage.EndPointResponse = result;
                }
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.ContentType = "text/xml";

        }

        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2"));
        }
        private string FillSuccessTemplateResult()
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                              <S:Header>
                                 <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTE3LjYyMQAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuODg2ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                              </S:Header>
                              <S:Body>
                                 <ns0:changeCustomerConfirmPassResponse xmlns:ns0=""http://ws.sepah.com/"">
                              <return><errorCode>SUCCESSFUL</errorCode></return>
                          </ns0:changeCustomerConfirmPassResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                              <S:Header>
                                 <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTE3LjYyMQAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuODg2ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                              </S:Header>
                              <S:Body>
                                 <ns0:changeCustomerConfirmPassResponse xmlns:ns0=""http://ws.sepah.com/"">
                              <return>
                                <dbSchemaType>AS</dbSchemaType>
                                 <description>{message.FaMessage}</description>
                                <errorCode>UNSUCCESSFUL</errorCode>
                              </return>
                          </ns0:changeCustomerConfirmPassResponse>
                       </S:Body>
                    </S:Envelope>";
        }
    }
}



//old
//﻿using Microsoft.Extensions.Logging;
//using Polly;
//using ServiceBus.ApiGateway.Core.Business.Cache;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Core.Business.RequestHandler;
//using System;
//using System.IO;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml.Linq;

//namespace Mediator.CIF.ChangeFixedPassCId
//{
//    public class Mediator : IMediator
//    {
//        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
//        {
//            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

//            if (IsBadRequest(xmlElement))
//            {
//                var message = await requestManager.GetResultMessageByRsCode(1038);
//                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
//                dispatcherMessage.ContentType = "text/xml";
//            }
//            else
//            {
//                var oldPass = xmlElement.GetXmlPropValue("arg1");
//                var newPass = xmlElement.GetXmlPropValue("arg2");
//                var client = await cacheService.GetClientAsync(dispatcherMessage.ApiKey);
//                var customerNumber = client.CIFNickname;

//                var xmlObject = $@"<?xml version=""1.0"" encoding=""utf-8""?>
//                                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
//                                <soap:Header/>
//                                  <soap:Body>
//                                    <ChangePasswordWithCustomerNumber xmlns=""http://baker.org/"">
//                                      <customerNumber>{customerNumber}</customerNumber>
//                                      <oldPassword>{oldPass}</oldPassword>
//                                      <newPassword>{newPass}</newPassword>
//                                      <newPasswordConfirmation>{newPass}</newPasswordConfirmation>
//                                    </ChangePasswordWithCustomerNumber>
//                                </soap:Body>
//                               </soap:Envelope>";
//                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(xmlObject);
//                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
//                dispatcherMessage.RequestHeaders.Remove("SOAPAction");
//            }
//        }

//        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
//        {
//            var endPointResponse = dispatcherMessage.EndPointResponse;
//            var result = string.Empty;
//            if (string.IsNullOrWhiteSpace(endPointResponse))
//            {
//                var message = await requestManager.GetResultMessageByRsCode(1443);
//                result = FillFailedTemplateResult(message);
//            }
//            else
//            {
//                dynamic serializedResult = null;
//                await Policy<dynamic>
//                  .Handle<InvalidOperationException>()
//                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>())
//                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

//                switch (serializedResult)
//                {
//                    case ResponseModel model:
//                        {
//                            if (model.Body.ChangePasswordWithCustomerNumberResponse != null)
//                            {
//                                var rsCode = model.Body.ChangePasswordWithCustomerNumberResponse.ChangePasswordWithCustomerNumberResult.ResultCode;
//                                var message = await requestManager.GetResultMessageByTitle(TranslateRsCode(rsCode));
//                                message.Title = rsCode;
//                                result = message.RsCode == 1 ? FillSuccessTemplateResult(model) : FillFailedTemplateResult(message);
//                            }
//                            else
//                            {
//                                var message = await requestManager.GetResultMessageByRsCode(1123);
//                                result = FillFailedTemplateResult(message);
//                            }
//                            break;
//                        }
//                    default:
//                        {
//                            var message = await requestManager.GetResultMessageByRsCode(1123);
//                            result = FillFailedTemplateResult(message);
//                            break;
//                        }
//                }
//            }

//            dispatcherMessage.EndPointResponse = result;
//            dispatcherMessage.ContentType = "text/xml";
//        }
//        private bool IsBadRequest(XElement model)
//        {
//            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
//                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
//                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2"));
//        }
//        private string FillSuccessTemplateResult(ResponseModel model)
//        {
//            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
//                              <S:Header>
//                                 <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTE3LjYyMQAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuODg2ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
//                              </S:Header>
//                              <S:Body>
//                                 <ns0:changeCustomerConfirmPassResponse xmlns:ns0=""http://ws.sepah.com/"">
//                              <return><errorCode>SUCCESSFUL</errorCode></return>
//                          </ns0:changeCustomerConfirmPassResponse>
//                       </S:Body>
//                    </S:Envelope>";
//        }
//        private string FillFailedTemplateResult(Message message)
//        {
//            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
//                              <S:Header>
//                                 <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTE3LjYyMQAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuODg2ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
//                              </S:Header>
//                              <S:Body>
//                                 <ns0:changeCustomerConfirmPassResponse xmlns:ns0=""http://ws.sepah.com/"">
//                              <return>
//                                <dbSchemaType>AS</dbSchemaType>
//                                 <description>{message.FaMessage}</description>
//                                <errorCode>UNSUCCESSFUL</errorCode>
//                              </return>
//                          </ns0:changeCustomerConfirmPassResponse>
//                       </S:Body>
//                    </S:Envelope>";
//        }

//        private string TranslateRsCode(string status)
//        {
//            switch (status.ToLower())
//            {
//                case "success": return "SuccessResult";
//                case "invalidusernameorpassword": return "UsernameOrPasswordIsWrong";
//                default: return status;
//            }
//        }
//    }
//}
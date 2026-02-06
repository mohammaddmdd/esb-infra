using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System;

namespace Mediator.CI.SepahSendSMSStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            var errorItem = new ErrorItem
            {
                ErrorMessage = "(خطا در ارسال پیامک)",
                RsCode = "12012"
            };

            if (string.IsNullOrWhiteSpace(xmlElement.GetXmlPropValue("mobileNumber")) ||
                xmlElement.GetXmlPropValue("mobileNumber").Length != 12)
            {
                errorItem = new ErrorItem
                {
                    ErrorMessage = "فرمت شماره تلفن همراه نادرست است",
                    RsCode = "101805"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(errorItem);
                return;
            }

            if (string.IsNullOrWhiteSpace(xmlElement.GetXmlPropValue("textMessage")))
            {
                errorItem = new ErrorItem
                {
                    ErrorMessage = "متن پیام را ارسال نمایید",
                    RsCode = "101164"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(errorItem);
                return;
            }

            if (IsBadRequest(xmlElement))
            {
                dispatcherMessage.EndPointResponse = GetBadResponseString(errorItem);
                return;
            }

            var sendSMS = new
            {
                MobileNumber = xmlElement.GetXmlPropValue("mobileNumber"),
                TextMessage = xmlElement.GetXmlPropValue("textMessage"),
            }.ToJson();

            dispatcherMessage.SetExtraValue("SendSMSRequest", sendSMS);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("sourceNumber"))
                || model.GetXmlPropValue("sourceNumber") != "6715000015"
                ;
        }

        private string CreateSepahResult()
        {
            return 
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHSABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyNwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDMxMS4zODMAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk4MTAwMy44MAAfd2VibG9naWMuYXBwLkNvcmVTTVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQAC1Y5NjExMTAuMjM1ACV3ZWJsb2dpYy5hcHAuQ29tbW9uTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzExMjMuMjEAAA==</WorkContext>
                    </S:Header>
                    <S:Body>
                        <ns0:sendSMSResponse xmlns:ns0=""http://ws/"">
                            <return>
                            <errorCode>SUCCESSFUL</errorCode>
                            </return>
                        </ns0:sendSMSResponse>
                    </S:Body>
                </S:Envelope>";

        }

        private string GetBadResponseString(ErrorItem item)
        {
            return 
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTkwMzExLjM4MwAA</WorkContext>
                        </S:Header>
                        <S:Body>
                            <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                <faultcode>ns0:Server</faultcode>
                                <faultstring>entities.GateException</faultstring>
                                <detail>
                                <ns0:GateException xmlns:ns0=""http://ws/"">
                                    <description/>
                                    <errorCode>{item?.RsCode}</errorCode>
                                    <errorMessage>{(string.IsNullOrWhiteSpace(item?.ErrorMessage) ? "خطای داخلی سیستم بانکی" : item.ErrorMessage)}</errorMessage>
                                    <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                    <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                                    <refId/>
                                </ns0:GateException>
                                </detail>
                            </ns0:Fault>
                        </S:Body>
                    </S:Envelope>";
        }
    }

}

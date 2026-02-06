using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;

namespace Mediator.CI.VerifyShetabCardStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            var request = new Request(xmlElement);
            var errorItem = new ErrorItem
            {
                ErrorMessage = "اطلاعات ورودي اشتباه مي باشد.",
                RsCode = "1202"
            };

            if (request.IsBadRequest())
            {
                dispatcherMessage.EndPointResponse = GetBadResponseString(errorItem);
                dispatcherMessage.FlowState = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(request.CardPassword) ||
                request.CardNumber.Length != 16)
            {
                errorItem = new ErrorItem
                {
                    ErrorMessage = "اطلاعات شماره کارت نامعتبر است",
                    RsCode = "101812"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(errorItem);
                dispatcherMessage.FlowState = false;
                return;
            }

 
            var verifyShetabCardRequest = new
            {
                request.CardNumber,
                Pin2 = request.CardPassword,
                ExpYear = int.Parse(request.ExpireDate.Substring(0, 2)),
                ExpMonth = int.Parse(request.ExpireDate.Substring(2, 2)),
                request.Cvv2,
                request.ClientIP,
                Terminal = "InternetBank"

            }.ToJson();
            dispatcherMessage.SetExtraValue("VerifyShetabCardRequest", verifyShetabCardRequest);
            dispatcherMessage.IsPreMediationStep = true;
        }


        private string CreateSepahResult()
        {
            return
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <S:Header>
                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHRABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDIxLjYyNQAjd2VibG9naWMuYXBwLkNhcmRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDMwMy4zMTMAGndlYmxvZ2ljLmFwcC5QR0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAQc2guN192MS4yXzk4MDkwMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDMwMy4zODEAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk4MTAwMS44MAAA</WorkContext>
                   </S:Header>
                   <S:Body>
                      <ns0:verifyShetabCardResponse xmlns:ns0=""http://ws/"">
                         <return>
                            <description>عملیات با موفقیت انجام پذیرفت</description>
                            <errorCode>SUCCESSFUL</errorCode>
                         </return>
                      </ns0:verifyShetabCardResponse>
                   </S:Body>
                </S:Envelope>";
        }

        private string GetBadResponseString(ErrorItem item)
        {
            return
                $@"
                <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTkwMzAzLjM4MQAA</WorkContext>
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

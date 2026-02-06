using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.SepahWebServiceGate.GetCustomerCardListRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var stream = new MemoryStream(dispatcherMessage.BodyBytes);
                var element = XElement.Load(stream);
                //var sessionId = element.Descendants().Single(n => n.Name == "arg0").Value;
                //var cifSessionObject = await requestManager.GetCIFSession(sessionId);
                //var apiKey = cifSessionObject.ApiKey;
                //var client = await requestManager.GetClientByApiKeyAsync(apiKey);
                var nickname = dispatcherMessage.Client.CIFNickname;
                var mediatorOptions = dispatcherMessage.ApiOptions;

                dispatcherMessage.EndPointModel.QueryStrings.Add("serviceName", "getCustomerCards");
                dispatcherMessage.EndPointModel.QueryStrings.Add("userName", mediatorOptions["CMSHttpUsername"]);
                dispatcherMessage.EndPointModel.QueryStrings.Add("password", mediatorOptions["CMSHttpPassword"]);
                dispatcherMessage.EndPointModel.QueryStrings.Add("customerNos", nickname);
                //var cmsUrl = mediatorOptions["CmsUrl"];
                //dispatcherMessage.EndPointModel.EndPointUri = $"{cmsUrl}?serviceName=getCustomerCards&userName={cmsHttpUsername}&password={cmsHttpPassword}&customerNos={nickname}";
                dispatcherMessage.ContentType = "text/xml";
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var stringBuilderResult = new StringBuilder();
                stringBuilderResult.AppendFormat("<Result>");
                stringBuilderResult.AppendFormat(dispatcherMessage.EndPointResponse);
                stringBuilderResult.AppendFormat("</Result>");

                var reader = new XmlTextReader(new StringReader(stringBuilderResult.ToString()));
                var serializer = new XmlSerializer(typeof(Result));
                var endpointResult = (Result)serializer.Deserialize(reader);
                var sepahCustomerString = new StringBuilder();
                sepahCustomerString.Append($@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                              <S:Header>
                                                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIdABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAIXdlYmxvZ2ljLmFwcC5BU01hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcwODEyLjg2MgAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMDkuNTQ2ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                                              </S:Header>
                                              <S:Body>
                                                <ns0:getCustomerCardListResponse xmlns:ns0=""http://ws.sepah.com/"">");

                foreach (var card in endpointResult.GeneralVo.cards)
                {
                    sepahCustomerString.Append(
                        $@"<return>
                          <accountList>
                            <accNum>1068302169402</accNum>
                            <accountType>KOOTAH_MODDAT_ABER_BANK</accountType>
                          </accountList>
                          <cardNum>{card.cardPAN}</cardNum>
                        </return>"
                    );
                }
                sepahCustomerString.Append(@"</ns0:getCustomerCardListResponse>
                                              </S:Body>
                                            </S:Envelope>");
                dispatcherMessage.EndPointResponse = sepahCustomerString.ToString();
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledOutFlowException", ex);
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


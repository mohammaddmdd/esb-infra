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

namespace Mediator.CIF.InquiryPayaSatna
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    message.EnMessage = "UNSUCCESSFUL";
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                    var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                    <list version=""2"">
                                                                      <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                          <usecase name=""inquiry-paya-satna""/>
                                                                      </usecases>
                                                                    </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                var result = string.Empty;
                if (string.IsNullOrWhiteSpace(endPointResponse))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1443);
                    message.EnMessage = "UNSUCCESSFUL";
                    result = FillFailedTemplateResult(message);
                }
                else
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                      .Handle<InvalidOperationException>()
                      .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                    if (serializedResult is ResponseModel castModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                        if (message.RsCode == 1)
                            result = FillSuccessTemplateResult(castModel);
                        else
                        {
                            message.FaMessage = castModel.ErrorMessage;
                            result = FillFailedTemplateResult(message);
                        }
                    }
                    else
                    {
                        var generalModel = (serializedResult as GeneralVO);
                        var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                        message.EnMessage = "UNSUCCESSFUL";
                        message.FaMessage = generalModel.errorMessage;
                        result = FillFailedTemplateResult(message, generalModel);
                    }
                }
                dispatcherMessage.EndPointResponse = result;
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
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0"));
        }
        private string FillSuccessTemplateResult(ResponseModel model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                             <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHbABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAld2VibG9naWMuYXBwLlBheWFTYXRuYUhvc3RBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcwNzIxLjY4ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:inquiryPayaSatnaResponse xmlns:ns0=""http://ws.sepah.com/"">
                              <return>
                                <paya>{(model.InquiryPayaVO.PayaStatusCode == "INQUIRY_PAYA_ENABLE" ? "ENABLE" : "DISABLE")}</paya>
                                <satna>{(model.InquirySatnaVO.SatnaStatusCode == "INQUIRY_SATNA_ENABLE" ? "ENABLE" : "DISABLE")}</satna>
                              </return>
                          </ns0:inquiryPayaSatnaResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string FillFailedTemplateResult(Message message, GeneralVO model = null)
        {
            return
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <S:Header>
                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                   </S:Header>
                   <S:Body>
                      <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <faultcode>ns0:Server</faultcode>
                         <faultstring>com.sepah.entities.model.GateException</faultstring>
                         <detail>
                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                               <description>{message.FaMessage}</description>
                               <errorCode>UNKNOWN_ERROR</errorCode>
                            </ns0:GateException>
                         </detail>
                      </ns0:Fault>
                   </S:Body>
                </S:Envelope>";
        }
    }
}

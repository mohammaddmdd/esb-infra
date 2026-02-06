using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.ClientInfo.FullUnBlockingAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));            
            var transactionTime = xmlElement.GetXmlPropValue("transactionTime").PadLeft(6,'0');
            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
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
                                                                        <usecase name=""full-unBlocking-account"">
                                                                            <parameter key=""transactionDate"" value=""{ReturnDateFormat(xmlElement.GetXmlPropValue("transactionDate"))}"" type=""constant""/>
                                                                            <parameter key=""transactionTime"" value=""{transactionTime}"" type=""constant""/>
                                                                            <parameter key=""iban"" value=""{xmlElement.GetXmlPropValue("iban")}"" type=""constant""/>
                                                                            <parameter key=""operatorCode"" value=""{xmlElement.GetXmlPropValue("operatorCode")}"" type=""constant""/>
                                                                            <parameter key=""terminalNumber"" value=""{xmlElement.GetXmlPropValue("terminalNumber")}"" type=""constant""/>
                                                                            <parameter key=""reasonBlockingAccount"" value=""otherBlockCause"" type=""constant""/>
                                                                            <parameter key=""letterDate"" value=""{ReturnDateFormat(xmlElement.GetXmlPropValue("letterDate"))}"" type=""constant""/>
                                                                            <parameter key=""letterNumber"" value=""{xmlElement.GetXmlPropValue("letterNumber")}"" type=""constant""/>
                                                                            <parameter key=""applicant"" value=""{xmlElement.GetXmlPropValue("applicant")}"" type=""constant""/>
                                                                            <parameter key=""traceNumber"" value=""{xmlElement.GetXmlPropValue("traceNumber")}"" type=""constant""/>
                                                                        </usecase>
                                                                      </usecases>
                                                                    </list>";                
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                message.EnMessage = "12012";
                result = FillFailedTemplateResult(message);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel castModel)
                {                    
                    if (!string.IsNullOrWhiteSpace(castModel.RsCode))
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                        if (message.RsCode == 1)
                            result = FillSuccessTemplateResult(castModel);
                        else
                        {
                            message.EnMessage = "12012";
                            message.FaMessage = castModel.ErrorMessage;
                            var newGeneralVo = new GeneralVO { responseDateTime = castModel.ResponseDateTime };
                            result = FillFailedTemplateResult(message, newGeneralVo);
                        }
                    }
                    else
                    {
                        var message = new Message { EnMessage = "12012", FaMessage = castModel.ErrorMessage };
                        var newGeneralVo = new GeneralVO { responseDateTime = castModel.ResponseDateTime };
                        result = FillFailedTemplateResult(message, newGeneralVo);
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    var message = new Message { EnMessage = "12012", FaMessage = generalModel.errorMessage };
                    result = FillFailedTemplateResult(message, generalModel);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex"))            ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType"))             ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName"))             ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword"))         ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence"))             ||
                   model.GetXmlPropValue("sequence")?.Length > 8                            ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("applicant"))            ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban"))                 ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("letterDate"))           ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("letterNumber"))         ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("operatorCode"))         ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("reasonBlockAccount"))   ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("terminalNumber"))       ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionDate"))      ||
                   model.GetXmlPropValue("transactionDate")?.Length != 8                    ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionTime"))      ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("traceNumber"))          ||
                   IsBadReason(model.GetXmlPropValue("reasonBlockAccount"));

        }
        private static string FillSuccessTemplateResult(ResponseModel model)
        {
            return @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                             <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:fullUnBlockingAccountResponse xmlns:ns0=""http://ws/"">
                              <return><errorCode>SUCCESSFUL</errorCode></return>
                          </ns0:fullUnBlockingAccountResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private static string FillFailedTemplateResult(Message message, GeneralVO model = null)
        {
            var exceptionTime = Convert.ToInt32(model?.responseDateTime.Substring(model.responseDateTime.LastIndexOf("-") + 1, model.responseDateTime.Length - model.responseDateTime.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString();
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>{message.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.responseDateTime?.Substring(0, 10)?.Replace("/", "")  ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(exceptionTime == "0" ? DateTime.Now.ToSepahTime(): exceptionTime)}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
      
        private static string ReturnDateFormat(string date)
        {
            return date?.Length == 8 ? date.Substring(0, 4) + "/" + date.Substring(4, 2) + "/" + date.Substring(6, 2) : "";
        }
        private static bool IsBadReason(string reason)
        {
            switch (reason.ToLower())
            {
                case "installments_delayed": return false;
                case "loan_bail": return false;
                case "execution_rule": return false;
                case "personal_request": return false;
                case "others": return false;
                default: return true;
            }
        }
    }
}

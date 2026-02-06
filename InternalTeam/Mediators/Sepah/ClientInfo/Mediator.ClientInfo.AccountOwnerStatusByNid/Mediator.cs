using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.ClientInfo.AccountOwnerStatusByNid
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            if (IsBadRequest(xmlElement))
                throw SepahGateException.InputParametersGateException("پارامترهای ورودی نا معتبر می باشند", "XML_PARSE_ERROR");
            else
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""windows-1252""?>
                                                                    <list version=""2"">
                                                                      <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                         <usecase name=""check-account-ownership-status-by-customer-national-code"">
                                                                            <parameter key=""nationalCode"" value=""{xmlElement.GetXmlPropValue("nationalCode")}"" type=""constant""/>
                                                                            <parameter key=""accountNumberOrIBAN"" value=""{xmlElement.GetXmlPropValue("accountNumber")}"" type=""constant""/>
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

            dynamic serializedResult = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

            if (serializedResult is ResponseModel castModel)
                result = FillSuccessTemplateResult(castModel);
            else
                result = FillFailedTemplateResult(serializedResult as GeneralVO);

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("accountNumber")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("nationalCode")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                   model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private string FillSuccessTemplateResult(ResponseModel model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                             <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:checkAccountOwnershipStatusByNationalCodeResponse xmlns:ns0=""http://ws/"">
                              <return>{model.IsCustomerAccountValid}</return>
                          </ns0:checkAccountOwnershipStatusByNationalCodeResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(GeneralVO model = null)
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
                                         <description>{model?.errorMessage ?? ""}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>{model?.errorMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.responseDateTime?.Substring(0, 10)?.Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(exceptionTime == "0" ? DateTime.Now.ToSepahTime() : exceptionTime)}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
    }
}

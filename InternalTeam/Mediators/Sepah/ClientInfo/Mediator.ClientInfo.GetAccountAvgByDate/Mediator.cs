using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.ClientInfo.GetAccountAvgByDate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "12012";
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
                                                                        <usecase name=""get-account-average-by-date"">
                                                                            <parameter key=""IBAN"" value=""{xmlElement.GetXmlPropValue("iban")}"" type=""constant""/>
                                                                            <parameter key=""fromDate"" value=""{xmlElement.GetXmlPropValue("dateFrom").AddSlashToDateString()}"" type=""constant""/>
                                                                            <parameter key=""toDate"" value=""{xmlElement.GetXmlPropValue("dateTo").AddSlashToDateString()}"" type=""constant""/>
                                                                            <parameter key=""dailyBalanceType"" value=""{GetBalanceType(xmlElement.GetXmlPropValue("dailyBalanceType"))}"" type=""constant""/>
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
                var message = await requestManager.GetResultMessageByRsCode(1197);
                message.EnMessage = "12012";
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
                    var rsCode = castModel.RsCode?.ToLower();
                    if (rsCode == "de_01")
                    {
                        result = FillSuccessTemplateResult(castModel);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                        message.EnMessage = "12012";
                        message.FaMessage = castModel.ErrorMessage;
                        result = FillFailedTemplateResult(message, castModel);
                    }
                }
                else
                {
                    var generalModel = serializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    message.EnMessage = "12012";
                    message.FaMessage = generalModel.errorMessage;
                    result = FillFailedTemplateResult(message, generalModel);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateFrom")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateTo")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("dailyBalanceType")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                    model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private string FillSuccessTemplateResult(ResponseModel model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MjAuNjIzACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTAwMi4zMjkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getAccountAverageByDateResponse xmlns:ns0=""http://ws/"">
                            <return>
                              <average>{model.Average.ToZeroDefault()}</average>
                             {CreateLoopData(model.AccountAverageByDateList.AccountAverageByDateVOList)}
                            </return>
                          </ns0:getAccountAverageByDateResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string FillFailedTemplateResult(Message message, ResponseModel model = null)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">
                                         rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkxNy4zMjQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAA
                              </WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>{message?.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.ResponseDateTime?.Substring(0, 10).Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                          <exceptionTime>{(model != null ? model.ResponseDateTime.ToSafeString().Split('-')[1].Replace(":", "").Replace(".", "") : DateTime.Now.ToSepahTime())}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, GeneralVO model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">
                                         rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkxNy4zMjQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAA
                              </WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>{message?.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.responseDateTime?.Substring(0, 10).Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(model != null ? model.responseDateTime.ToSafeString().Split('-')[1].Replace(":", "").Replace(".", "") : DateTime.Now.ToSepahTime())}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
        private string CreateLoopData(List<AccountAverageByDateVO> models)
        {
            var sb = new StringBuilder();
            foreach (var iteam in models)
            {
                sb.Append(
                    $@"<frequentAmountList>
                          <amount>{iteam.Amount.ToZeroDefault()}</amount>
                          <count>{iteam.Count.ToZeroDefault()}</count>
                        </frequentAmountList>"
                    );
            }
            return sb.ToString();
        }

        public string GetBalanceType(string status)
        {
            switch (status.ToLower())
            {
                case "last": return "1";
                case "minimum": return "2";
                default: return "";
            }
        }
    }
}

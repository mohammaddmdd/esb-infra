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

namespace Mediator.ClientInfo.GetAccountStatusChangeList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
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
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>                                                                
                                                                    <list version=""2"">
                                                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                        <usecase name=""get-account-status-change-list"">
                                                                           <parameter key=""IBAN"" value=""{xmlElement.GetXmlPropValue("iban")}"" type=""constant""/>
                                                                        </usecase>
                                                                    </usecases>
                                                                    </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var clientInfo = new ClientInfo
                {
                    GateIndex = xmlElement.GetXmlPropValue("gateIndex"),
                    GateType = xmlElement.GetXmlPropValue("gateType"),
                    Sequence = xmlElement.GetXmlPropValue("sequence")
                };
                dispatcherMessage.SetExtraValue("clientInfo", clientInfo);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;

            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1197);

                result = FillFailedTemplateResult(message);
            }
            else
            {                
                GeneralVO serializedResult = null;
                await Policy<GeneralVO>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.rsCode);

                if (serializedResult is ResponseModel castModel)
                {                   
                    if (message.RsCode == 1)
                    {
                        castModel.AccountStatusChangeList.clientInfo = dispatcherMessage.GetExtraValue<ClientInfo>("clientInfo");
                        result = FillSuccessTemplateResult(castModel);
                    }
                    else
                    {                        
                        message.FaMessage = castModel.errorMessage;
                        result = FillFailedTemplateResult(message, castModel);
                    }
                }
                else
                {
                    var generalModel = serializedResult;                    
                    message.FaMessage = generalModel.errorMessage;
                    result = FillFailedTemplateResult(message, generalModel);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private static bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                    model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private static string FillSuccessTemplateResult(ResponseModel model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getAccountStatusChangeListResponse xmlns:ns0=""http://ws/"">
                              {CreateLoopData(model.AccountStatusChangeList)}
                          </ns0:getAccountStatusChangeListResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, GeneralVO model = null)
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
                                         <exceptionTime>{Convert.ToInt32(model?.responseDateTime.Substring(model.responseDateTime.LastIndexOf("-") + 1, model.responseDateTime.Length - model.responseDateTime.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString() ?? DateTime.Now.ToSepahTime()}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
        private static string CreateLoopData(AccountStatusChangeList models)
        {
            var sb = new StringBuilder();
            models?.AccountStatusChangeVOList?.ForEach(item => {
                sb.Append(
                    $@"<return>
                          <accountNumber>{item.AccountNumber?.Replace(".", "").ToZeroDefault()}</accountNumber>
                          <accountStatusActionType>{(string.IsNullOrEmpty(item.AccountStatusActionType.Name) ? "ORIGIN" : item.AccountStatusActionType.Name)}</accountStatusActionType>
                          <accountStatusRecordType>{(string.IsNullOrEmpty(item.AccountStatusRecordType.Name) ? "NORMAL" : item.AccountStatusRecordType.Name)}</accountStatusRecordType>
                          <applicant>{item.Applicant}</applicant>
                          <blockingAmount>{item.BlockingAmount.ToZeroDefault()}</blockingAmount>
                          <gateIndex>{models.clientInfo.GateIndex}</gateIndex>
                          <gateSequence>{models.clientInfo.Sequence}</gateSequence>
                          <gateType>{models.clientInfo.GateType}</gateType>
                          <letterDate>{item.LetterDate?.Replace("/", "").ToZeroDefault()}</letterDate>
                          <letterNumber>{item.LetterNumber}</letterNumber>
                          <operatorCode>0</operatorCode>
                          <reasonBlockAccount>{(string.IsNullOrEmpty(item.ReasonBlockAccount.Name) ? "OTHERS" : item.ReasonBlockAccount.Name)}</reasonBlockAccount>
                          <terminalNumber></terminalNumber>
                          <traceNumber>{item.TraceNumber.ToZeroDefault()}</traceNumber>
                          <transactionDate>{item.TransactionDate?.Replace("/", "").ToZeroDefault()}</transactionDate>
                          <transactionTime>{item.TransactionTime?.Replace(":", "").Replace(".", "").Substring(0, 6).ToZeroDefault()}</transactionTime>
                       </return>"
                    );
            });            
            return sb.ToString();
        }
    }
}

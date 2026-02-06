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

namespace Mediator.ClientInfo.InquiryOtherBankIbanInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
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

                var requestModel = RequestModel.Set(xmlElement);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                <list>
                                                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                                                        <usecase usePattern=""true"" pattern=""deposit-iban-inquiry-send.txt"" subsystem=""deposit"" name=""deposit-iban-inquir-send"">
                                                                            <request no=""1"">
                                                                                <parameter key=""isGovernmentAccount"" value=""False"" type=""constant"" />
                                                                                <parameter key=""depositIBAN"" value=""{requestModel.Iban}"" type=""constant"" />
                                                                                <parameter key=""bankId"" value="" select b.id from Bank b where b.swiftCode ='BKMTIRTHXXX'"" type=""query"" />
                                                                                <parameter key=""printErrorInResultPage"" value=""false"" type=""constant"" />
                                                                                <parameter key=""inquiryAmount"" value="""" type=""constant"" />
                                                                                <parameter key=""billIdentification"" value=""{requestModel.PaymentId ?? ""}"" type=""constant"" />
                                                                            </request>
                                                                            <request no=""2"">
                                                                                <parameter key=""depositIBAN"" value=""{requestModel.Iban}"" type=""constant"" />
                                                                            </request>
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
                message.EnMessage = "UNSUCCESSFUL";
                result = FillFailedTemplateResult(message, null);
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
                    {
                        result = FillSuccessTemplateResult(castModel);
                    }
                    else
                    {
                        message.EnMessage = "UNSUCCESSFUL";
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
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban")) ||
                  (string.IsNullOrWhiteSpace(model.GetXmlPropValue("paymentId")) && model.GetXmlPropValue("paymentId")?.Length > 30) ||
                  string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                   model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private string FillSuccessTemplateResult(ResponseModel model)
        {
            string status = GetAccountStatus(model.AccountStatus);
            string accNum = model.AccountNumber?.Replace(".", "");
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAmd2VibG9naWMuYXBwLkFjY291bnRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgyOS45ODMAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:inquiryOtherBankIbanInfoResponse xmlns:ns0=""http://ws/"">
                             <return>
                                <referenceNumber>{model.ReferenceNumber}</referenceNumber>
                                <accountComment>{model.AccountComment}</accountComment>
                                <accountNumber>{accNum}</accountNumber>
                                <accountStatus>{status}</accountStatus>
                                <ibanAccountOwnerList>
                                   <firstName>{model.AccountOwner?.AccountOwnerVo?.FirstName}</firstName>
                                   <lastName>{model.AccountOwner?.AccountOwnerVo?.LastName}</lastName>
                                </ibanAccountOwnerList>
                                <paymentCode>{model.PaymentCode}</paymentCode>
                                <paymentCodeValid>{(model.PaymentCodeValid.ToSafeString().ToLower() == "true" ? "1" : "0")}</paymentCodeValid>
                             </return>
                          </ns0:inquiryOtherBankIbanInfoResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string GetAccountStatus(string accountStatus)
        {
            switch (accountStatus)
            {
                case "02": return "NORMAL";
                case "03": return "BLOCK_WITH_DEPOSIT";
                case "04": return "BLOCK_WITHOUT_DEPOSIT";
                case "05": return "IDLE";
                case "06": return "ERROR_IN_RESPONSE";
                case "07": return "OTHERS";
                case "21": return "DELETED";
                default: return "NORMAL";
            }
        }

        private string FillFailedTemplateResult(Message message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAmd2VibG9naWMuYXBwLkFjY291bnRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgyOS45ODMAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:inquiryOtherBankIbanInfoResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <errorMessageList>
                                   <description>{message.FaMessage}</description>
                                   <errorCode>{message.EnMessage}</errorCode>
                                </errorMessageList>
                                <paymentCode>0</paymentCode>
                                <paymentCodeValid>0</paymentCodeValid>
                             </return>
                          </ns0:inquiryOtherBankIbanInfoResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, GeneralVO model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAmd2VibG9naWMuYXBwLkFjY291bnRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgyOS45ODMAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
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
                                         <exceptionDate>{model?.responseDateTime?.Substring(0, 10)?.Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{Convert.ToInt32(model?.responseDateTime.Substring(model.responseDateTime.LastIndexOf("-") + 1, model.responseDateTime.Length - model.responseDateTime.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString() ?? DateTime.Now.ToSepahTime()}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }

    }
}

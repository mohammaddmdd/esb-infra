using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.ClientInfo.GetCustomerAccountList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
            if (string.IsNullOrEmpty(customerNumber))
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                customerNumber = xmlElement.GetXmlPropValue("customerId");
                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }
            }
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
                                                                <list version=""2"">
                                                                  <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                    <usecase name=""get-customer-account-list"">
                                                                        <parameter key=""customerId"" value=""{customerNumber}"" type=""constant""/>
                                                                    </usecase>
                                                                 </usecases>
                                                                </list>";
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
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
                    var rsCode = castModel.RsCode.ToLower();
                    if (rsCode == "de_01")
                    {
                        var ibanAndAccountNumberList = castModel.CustomerAccountList.AccountVO.Select(x => x.AccNum).ToList();
                        ibanAndAccountNumberList.AddRange(castModel.CustomerAccountList.AccountVO.Select(x => x.Iban));

                        dispatcherMessage.SetExtraValue("IbanAndAccountNumberList", ibanAndAccountNumberList);

                        result = FillSuccessTemplateResult(castModel.CustomerAccountList.AccountVO);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                        message.FaMessage = castModel.ErrorMessage;
                        result = FillFailedTemplateResult(message);
                        dispatcherMessage.SetExtraValue("EndpointMessage", message);
                    }
                }
                else
                {
                    var generalModel = serializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    message.FaMessage = generalModel.errorMessage;
                    result = FillFailedTemplateResult(message, generalModel);
                    dispatcherMessage.SetExtraValue("EndpointMessage", message);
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
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("customerId")) ||
                    model.GetXmlPropValue("sequence")?.Length > 8 ||
                !long.TryParse(model.GetXmlPropValue("customerId").ToSafeString(), out var _);
        }

        private string FillSuccessTemplateResult(List<AccountVO> model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">
                                         rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAAA==
                              </WorkContext>
                            </S:Header>
                            <S:Body>
                               <ns0:getCustomerAccountListResponse xmlns:ns0=""http://ws/"">
                                   {CreateLoopData(model)}
                               </ns0:getCustomerAccountListResponse>
                            </S:Body>
                      </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, AccountVO model = null)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">
                                         rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==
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
                                         <exceptionDate>{model?.CreateDate?.Substring(0, 10).Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(model != null ? model.CreateDate.ToSafeString().Split('-')[1].Replace(":", "").Replace(".", "") : DateTime.Now.ToSepahTime())}</exceptionTime>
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
                                        rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAAA==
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
        private string CreateLoopData(List<AccountVO> models)
        {
            var sb = new StringBuilder();
            foreach (var item in models)
            {
                var oldAccountTypeNumber = item.OtherValues.GetValue("oldAccountTypeNumber");
                int.TryParse(oldAccountTypeNumber, out var index);
                var accountType = index.GetAccountTypeValue();

                var accNum = item.AccNum.Replace(".", "");
                if (item.AccountStatus.Name == "IDEL")
                    item.AccountStatus.Name = "IDLE";

                var accountCustomerTypeName = item.AccountCustomerTypeVO?.Name?.ToUpper()?.Split("_")?.ToArray();
                var accountOwnershipTypeName = item.AccountOwnershipType?.Name?.ToUpper();
                if (accountCustomerTypeName != null && accountCustomerTypeName.Any())
                {
                    if (accountCustomerTypeName.Contains("SINGLE"))
                    {
                        switch (accountOwnershipTypeName)
                        {
                            case "LEGAL_IRANIAN":
                            case "LEGAL_FOREIGN":
                                item.AccountOwnershipType.Name = "LEGAL";
                                break;
                            case "REAL_IRANIAN":
                            case "REAL_FOREIGN":
                                item.AccountOwnershipType.Name = "REAL";
                                break;
                        }
                    }
                    if (accountCustomerTypeName.Contains("SHARE"))
                    {
                        item.AccountOwnershipType.Name = "REAL_JOINT";
                    }
                }

                sb.Append(
                    $@"<return>
                            <accNum>{accNum}</accNum>
                            <accountOwnershipType>{item.AccountOwnershipType.Name}</accountOwnershipType>
                            <accountStatus>{item.AccountStatus.Name}</accountStatus>
                            <accountType>{accountType}</accountType>
                            <actualAmount>{item.ActualAmount.ToSafeInt()}</actualAmount>
                            <availableAmount>{item.AvailableAmount.ToSafeInt()}</availableAmount>
                            <bedAmount>{item.BedAmount.ToSafeInt()}</bedAmount>
                            <besAmount>{item.BesAmount.ToSafeInt()}</besAmount>
                            <blockAmount>{item.BlockAmount.ToZeroDefault()}</blockAmount>
                            <blockDate>{item.BlockDate?.Replace("/", "")}</blockDate>
                            <createBranchCode>{item.CreateBranchCode.ToZeroDefault()}</createBranchCode>
                            <createDate>{item.CreateDate?.Replace("/", "")}</createDate>
                            <haveSupportType>{item.AccountHaveSupportType.Name}</haveSupportType>
                            <iban>{item.Iban}</iban>
                            <lastChangeDate>{item.LastChangeDate?.Replace("/", "")}</lastChangeDate>
                            <rightOfWithdrawalType>{item.RightOfWithdrawalType.Name}</rightOfWithdrawalType>
                            <signCount>{item.SignCount.ToZeroDefault()}</signCount>
                            <signDescription>{item.SignDescription}</signDescription>
                            <customerList></customerList>
                            <stampCount>{item.StampCount.ToZeroDefault()}</stampCount>
                            <trusteeBranchCode>{item.TrusteeBranchCode.ToZeroDefault()}</trusteeBranchCode>
                            <errorMessageList></errorMessageList>
                            <id>0</id>
                        </return>"
                    );
            }
            return sb.ToString();
        }
    }
}

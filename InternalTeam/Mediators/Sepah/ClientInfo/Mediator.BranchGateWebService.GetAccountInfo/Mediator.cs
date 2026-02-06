using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.BranchGateWebService.GetAccountInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                dispatcherMessage.ContentType = "text/xml";
            }
            else
            {
                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""get-account-info"">
                                            <parameter key=""depositNumberOrIBAN"" value=""{xmlElement.GetXmlPropValue("accountNumber")}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            dynamic serializedResult = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<AccountVO>());

            switch (serializedResult)
            {
                case AccountVO response:

                    if (response.RsCode.ToLower() == "de_01")
                    {
                        var oldAccountTypeNumber = response.OtherValues.GetValue("oldAccountTypeNumber");
                        int.TryParse(oldAccountTypeNumber, out var index);
                        var accountType = index.GetAccountTypeValue();

                        dispatcherMessage.EndPointResponse = FillSuccessTemplateResult(response, accountType);
                    }
                    else
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(response.ErrorMessage);
                    break;
                case GeneralVO generalVo:
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(generalVo.errorMessage);
                    break;
                default:
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                    break;
            }
            dispatcherMessage.ContentType = "text/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("accountNumber")) ||
                   //string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                   model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private string FillSuccessTemplateResult(AccountVO response, string accountType)
        {
            var accountCustomerTypeName = response.AccountCustomerTypeVO?.Name?.ToUpper()?.Split("_")?.ToArray();
            var accountOwnershipTypeName = response.AccountOwnershipType?.Name?.ToUpper();
            if (accountCustomerTypeName != null && accountCustomerTypeName.Any())
            {
                if (accountCustomerTypeName.Contains("SINGLE"))
                {
                    switch (accountOwnershipTypeName)
                    {
                        case "LEGAL_IRANIAN":
                        case "LEGAL_FOREIGN":
                            response.AccountOwnershipType.Name = "LEGAL";
                            break;
                        case "REAL_IRANIAN":
                        case "REAL_FOREIGN":
                            response.AccountOwnershipType.Name = "REAL";
                            break;
                    }
                }
                if (accountCustomerTypeName.Contains("SHARE"))
                {
                    response.AccountOwnershipType.Name = "REAL_JOINT";
                }
            }
            return $@"
                    <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNzMwLjMwOAAid2VibG9naWMuYXBwLkvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc2AAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getAccountInfoResponse xmlns:ns0=""http://ws/"">
                             <return>
                                <accNum>{response.AccNum.ToZeroDefault().Replace(".", "").ToSafeLong()}</accNum>
                                <accountOwnershipType>{response.AccountOwnershipType.Name}</accountOwnershipType>
                                <accountStatus>{response.AccountStatus.Name}</accountStatus>
                                <accountType>{accountType}</accountType>
                                <actualAmount>{response.ActualAmount.ToZeroDefault()}</actualAmount>
                                <availableAmount>{response.AvailableAmount.ToZeroDefault()}</availableAmount>
                                <bedAmount>{response.BedAmount.ToZeroDefault()}</bedAmount>
                                <besAmount>{response.BesAmount.ToZeroDefault()}</besAmount>
                                <blockAmount>{response.BlockAmount.ToZeroDefault()}</blockAmount>
                                <blockDate>{response.BlockDate.ToSafeSepahDate()}</blockDate>
                                <signDescription>{response.SignDescription}</signDescription>
                                <createBranchCode>{response.CreateBranchCode.ToZeroDefault()}</createBranchCode>
                                <createDate>{response.CreateDate.ToSafeSepahDate()}</createDate>
                                <haveSupportType>{response.AccountHaveSupportType.Name}</haveSupportType>
                                <iban>{response.Iban}</iban>
                                <lastChangeDate>{response.LastChangeDate.ToSafeSepahDate()}</lastChangeDate>
                                <rightOfWithdrawalType>{response.RightOfWithdrawalType.Name}</rightOfWithdrawalType>
                                <signCount>{response.SignCount.ToZeroDefault()}</signCount>
                                <stampCount>{response.StampCount.ToZeroDefault()}</stampCount>
                                <trusteeBranchCode>{response.CreateBranchCode}</trusteeBranchCode>
                                <id>0</id>
                             </return>
                          </ns0:getAccountInfoResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAM+ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACV3ZWJsb2dpYy5hcHAuUGF5YVNhdG5hSG9zdEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzA3MjEuNjgAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuNDgzAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                          <ns0:getAccountInfoResponse xmlns:ns0=""http://ws/"">
                             <return>
                                <errorMessageList>
                                   <description>{message}</description>
                                   <errorCode>UNSUCCESSFUL</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:getAccountInfoResponse>
                       </S:Body>
                    </S:Envelope>";
        }
    }
}

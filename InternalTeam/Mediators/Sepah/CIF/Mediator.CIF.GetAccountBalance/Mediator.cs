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
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.CIF.GetAccountBalance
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
                    var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];


                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""get-account-info"">
                                            <parameter key=""depositNumberOrIBAN"" value=""{xmlElement.GetXmlPropValue("arg2")}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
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
                string result;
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
                      .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                    if (serializedResult is ResponseModel)
                    {
                        var castModel = serializedResult as ResponseModel;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                        var rsCode = castModel.RsCode.ToLower();
                        result = rsCode == "de_01" ?
                        FillSuccessTemplateResult(castModel) :
                        FillFailedTemplateResult(message);
                    }
                    else
                    {
                        var castModel = serializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.rsCode);
                        message.EnMessage = "UNSUCCESSFUL";
                        result = FillFailedTemplateResult(message, castModel);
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
        private static bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2"));
        }

        private string FillSuccessTemplateResult(ResponseModel model)
        {
            var accountCustomerTypeName = model.AccountCustomerTypeVO?.Name?.ToUpper()?.Split("_")?.ToArray();
            var accountOwnershipTypeName = model.AccountOwnershipType?.Name?.ToUpper();
            if (accountCustomerTypeName != null && accountCustomerTypeName.Any())
            {
                if (accountCustomerTypeName.Contains("SINGLE"))
                {
                    switch (accountOwnershipTypeName)
                    {
                        case "LEGAL_IRANIAN":
                        case "LEGAL_FOREIGN":
                            model.AccountOwnershipType.Name = "LEGAL";
                            break;
                        case "REAL_IRANIAN":
                        case "REAL_FOREIGN":
                            model.AccountOwnershipType.Name = "REAL";
                            break;
                    }
                }
                if (accountCustomerTypeName.Contains("SHARE"))
                {
                    model.AccountOwnershipType.Name = "REAL_JOINT";
                }
            }
            int.TryParse(model.AccountStatus?.Code, out int index);
            var accountStatus = GetAccountStatusValue(index);

            var oldAccountTypeNumber = model.OtherValues.GetValue("oldAccountTypeNumber");
            int.TryParse(oldAccountTypeNumber, out index);
            var accountType = index.GetAccountTypeValue();


            int.TryParse(model.RightOfWithdrawalType?.Code, out index);
            var rightOfWithdrawalType = GetRightOfWithdrawalTypeValue(index);


            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIiABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getAccountBalanceResponse xmlns:ns0=""http://ws.sepah.com/"">
                              <return>
                             <accNum>{model.AccNum.Replace(".", "")}</accNum>
                             <accountOwnershipType>{model.AccountOwnershipType.Name}</accountOwnershipType>
                             <accountStatus>{accountStatus}</accountStatus>
                             <accountType>{accountType}</accountType>
                             <actualAmount>{model.ActualAmount.ToSafeNullEmpty("0")}</actualAmount>
                             <availableAmount>{model.AvailableAmount.ToSafeNullEmpty("0")}</availableAmount>
                             <bedAmount>{model.BedAmount.ToSafeNullEmpty("0")}</bedAmount>
                             <besAmount>{model.BesAmount.ToSafeNullEmpty("0")}</besAmount>
                             <blockAmount>{model.BlockAmount.ToSafeNullEmpty("0")}</blockAmount>
                             <blockDate>{model.BlockDate.Replace("/", "")?.ToSafeNullEmpty("")}</blockDate>
                             <createBranchCode>{model.CreateBranchCode.ToSafeNullEmpty("0")}</createBranchCode>
                             <createDate>{model.CreateDate.Replace("/", "")?.ToSafeNullEmpty("")}</createDate>
                             <iban>{model.Iban}</iban>
                             <lastChangeDate>{model.LastChangeDate.Replace("/", "")?.ToSafeNullEmpty("")}</lastChangeDate>
                             <rightOfWithdrawalType>{rightOfWithdrawalType}</rightOfWithdrawalType>
                             <signCount>{model.SignCount.ToSafeNullEmpty("0")}</signCount>
                             <stampCount>{model.StampCount.ToSafeNullEmpty("0")}</stampCount>
                            </return>        
                          </ns0:getAccountBalanceResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, GeneralVO model = null)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
             <S:Header>
                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
             </S:Header>
             <S:Body>
                 <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <faultcode>ns0:Server</faultcode>
                    <faultstring>com.sepah.entities.model.GateException</faultstring>
                    <detail>
                       <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                          <description>{message?.FaMessage ?? ""}</description>
                          <errorCode>UNKNOWN_ERROR</errorCode>
                       </ns0:GateException>
                    </detail>
                 </ns0:Fault>
              </S:Body>";

        }
        public enum AccountOwnershipType
        {

            /// <remarks/>
            REAL,

            /// <remarks/>
            LEGAL,

            /// <remarks/>
            REAL_JOINT
        }

        public string GetAccountStatusValue(int index)
        {
            return Enum.IsDefined(typeof(AccountStatus), index) ? ((AccountStatus)index).ToString() : "NORMAL";
        }

        public enum AccountStatus
        {

            /// <remarks/>
            NORMAL = 0,

            /// <remarks/>
            BLOCK = 1,

            /// <remarks/>
            IDLE = 2,

            /// <remarks/>
            DELETED = 3,
        }

        public string GetRightOfWithdrawalTypeValue(int index)
        {
            return Enum.IsDefined(typeof(RightOfWithdrawalType), index) ? ((RightOfWithdrawalType)index).ToString() : "NO_VALUE";
        }
        public enum RightOfWithdrawalType
        {

            /// <remarks/>
            NO_VALUE,

            /// <remarks/>
            SEPERATELEY,

            /// <remarks/>
            COLLECTIVELY,
        }




    }
}

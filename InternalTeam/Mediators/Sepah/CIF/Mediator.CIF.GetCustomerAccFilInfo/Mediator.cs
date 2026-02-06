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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Mediator.CIF.GetCustomerAccFilInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accountsData = dispatcherMessage.GetExtraValue<string>("CustomersDepositsVO").JsonDeserialize<List<CustomersDepositsVO>>();
                if (!dispatcherMessage.GetExtraValues().ContainsKey("AccountIndex"))
                    dispatcherMessage.SetExtraValue("AccountIndex", 0);
                else
                    dispatcherMessage.SetExtraValue("AccountIndex", dispatcherMessage.GetExtraValue<int>("AccountIndex") + 1);

                var accountIndex = dispatcherMessage.GetExtraValue<int>("AccountIndex");

                logger.LogInformation($"Try to FillCustomerAccountInfo. index: {accountIndex}, account count: {accountsData.Count}.");

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var corePassword = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{corePassword}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""get-account-info"">
                                            <parameter key=""depositNumberOrIBAN"" value=""{accountsData[accountIndex].DepositNumber}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUrl;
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
            string result;

            try
            {
                if (!dispatcherMessage.GetExtraValues().ContainsKey("AccountInfoes"))
                    dispatcherMessage.SetExtraValue("AccountInfoes", new List<string>());

                var accountInfoes = dispatcherMessage.GetExtraValue<List<string>>("AccountInfoes");

                accountInfoes.Add(dispatcherMessage.EndPointResponse);

                var accounts = dispatcherMessage
                    .GetExtraValue<string>("CustomersDepositsVO")
                    .JsonDeserialize<List<CustomersDepositsVO>>();

                if (accounts.Count <= accountInfoes.Count)
                {
                    var cardsJson = dispatcherMessage.GetExtraValue<string>("MEDIATOR.CIF.GETCUSTOMERCARDLIST");

                    var cards = string.IsNullOrEmpty(cardsJson) ? null : cardsJson.JsonDeserialize<List<CardVO>>();

                    var accountVos = new List<AccountVO>();

                    foreach (var item in accountInfoes)
                    {
                        var account = await CastAccounts(item.ToSafeString());
                        if (account != null)
                            accountVos.Add(account);
                    }

                    if (accountVos.Count > 0)
                        result = FillSuccessResult(accountVos, cards);
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1038);
                        message.EnMessage = "UNSUCCESSFUL";
                        result = FillFailedTemplateResult(message);
                    }
                }
                else
                {
                    dispatcherMessage.SetExtraValue("AccountInfoes", accountInfoes);
                    dispatcherMessage.RepeatMediatorStep = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "UNSUCCESSFUL";
                result = FillFailedTemplateResult(message);
            }

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private static async Task<AccountVO> CastAccounts(string xmlInput)
        {
            dynamic serializedResult = null;
            AccountVO accountVo = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async cancellationToken => serializedResult = await xmlInput.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await xmlInput.XmlDeserialize<AccountVO>());

            //GetCustomerAccounts.AccountVO item = new GetCustomerAccounts.AccountVO();
            switch (serializedResult)
            {
                case AccountVO response:
                    var endpointResult = await xmlInput.XmlDeserialize<AccountVO>();
                    if (response.RsCode.ToLower() == "de_01")
                    {
                        accountVo = endpointResult;

                    }
                    break;
                    //case GeneralVO go:
                    //    var errorEndpointResult = await xmlInput.XmlDeserialize<GeneralVO>();
                    //    break;
            }

            return accountVo;
        }
        private string FillSuccessResult(List<AccountVO> accounts, List<CardVO> cards)
        {
            var responseXml = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <S:Header>
                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIdABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAIXdlYmxvZ2ljLmFwcC5BU01hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjg4OQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                   </S:Header>
                   <S:Body>
                      <ns0:getCustomerAccountsResponse xmlns:ns0=""http://ws.sepah.com/"">
                        {FillRootResponse(accounts, cards)}
                      </ns0:getCustomerAccountsResponse>
                   </S:Body>
                </S:Envelope>";

            return responseXml;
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
        public enum accountStatus
        {
            NORMAL = 0,
            BLOCK = 1,
            IDLE = 8,
            DELETED = 9,
        }
        private string FillRootResponse(List<AccountVO> accounts, List<CardVO> cards)
        {

            var responseXml = string.Empty;
            foreach (var account in accounts)
            {
                var oldAccountTypeNumber = account.OtherValues.GetValue("oldAccountTypeNumber");
                int.TryParse(oldAccountTypeNumber, out var index);
                var accountType = index.GetAccountTypeValue();


                var accountStatus = (accountStatus)account.AccountStatus?.Code.ToSafeInt();
                var lastChangeDate = account.LastChangeDate?.Replace("/", "");

                var accountCustomerTypeName = account.AccountCustomerTypeVO?.Name?.ToUpper()?.Split("_")?.ToArray();
                var accountOwnershipTypeName = account.AccountOwnershipType?.Name?.ToUpper();
                if (accountCustomerTypeName != null && accountCustomerTypeName.Any())
                {
                    if (accountCustomerTypeName.Contains("SINGLE"))
                    {
                        switch (accountOwnershipTypeName)
                        {
                            case "LEGAL_IRANIAN":
                            case "LEGAL_FOREIGN":
                                account.AccountOwnershipType.Name = "LEGAL";
                                break;
                            case "REAL_IRANIAN":
                            case "REAL_FOREIGN":
                                account.AccountOwnershipType.Name = "REAL";
                                break;
                        }
                    }
                    if (accountCustomerTypeName.Contains("SHARE"))
                    {
                        account.AccountOwnershipType.Name = "REAL_JOINT";
                    }
                }

                responseXml +=
                    $@"<return>
                        <account>
                           <accNum>{account.AccNum?.Replace(".", "").ToZeroDefault()}</accNum>
                           <accountOwnershipType>{account.AccountOwnershipType?.Name}</accountOwnershipType>
                           <accountStatus>{accountStatus}</accountStatus>
                           <accountType>{accountType}</accountType>
                           <actualAmount>{account.ActualAmount?.ToZeroDefault()}</actualAmount>
                           <availableAmount>{account.AvailableAmount}</availableAmount>
                           <bedAmount>{account.BedAmount?.ToZeroDefault()}</bedAmount>
                           <besAmount>{account.BesAmount?.ToZeroDefault()}</besAmount>
                           <blockAmount>{account.BlockAmount?.ToZeroDefault()}</blockAmount>
                           <blockDate>{(string.IsNullOrEmpty(account.BlockDate) ? "0" : account.BlockDate.Replace("/", ""))}</blockDate>
                            {(cards != null ? GetAccountCardsXML(account, cards) : "<cardList></cardList>")}
                           <createBranchCode>{account.CreateBranchCode?.ToZeroDefault()}</createBranchCode>
                           <createDate>{(string.IsNullOrEmpty(account.CreateDate) ? "" : account.CreateDate.Replace("/", ""))}</createDate>
                           <iban>{account.Iban}</iban>
                           <lastChangeDate>{(string.IsNullOrEmpty(lastChangeDate) ? "" : (account.LastChangeDate.Length > 8 ? account.LastChangeDate.Substring(0, 8) : account.LastChangeDate))}</lastChangeDate>
                           <signCount>{account.SignCount?.ToZeroDefault()}</signCount>
                           <stampCount>{account.StampCount?.ToZeroDefault()}</stampCount>
                        </account>
                        <fCustId>0</fCustId>
                        {FillLimitation()}
                        <status>true</status>
                     </return>";

            }
            return responseXml;
        }

        private string GetAccountCardsXML(AccountVO account, List<CardVO> cards)
        {
            var cardxml = string.Empty;
            var selectedCards = cards.Where(e => e.MainDepositNumber == account.AccNum).ToList();
            if (selectedCards == null || selectedCards.Count == 0)
                cardxml = "<cardList></cardList>";
            else
            {
                cardxml += "<cardList>";

                foreach (var card in selectedCards)
                    cardxml += $@"<cardNum>{card.CardPAN}</cardNum>";

                cardxml += "</cardList>";
            }
            return cardxml;

        }
        private static string FillLimitation()
        {
            return $@"<limitationAccountList>
               <bankLimitation>
                  <accountType>KOOTAH_MODDAT_ABER_BANK</accountType>
                  <confirm>
                     <code>0</code>
                     <description>رمز ثابت</description>
                     <name>Static</name>
                  </confirm>
                  <gate>
                     <code>5</code>
                     <latinName>INTERANET</latinName>
                     <name>اینترانت</name>
                  </gate>
                  <payLimitDaily>999999999999999</payLimitDaily>
                  <payLimitMonthly>999999999999999</payLimitMonthly>
                  <payLimitMonthlyRisk>999999999999999</payLimitMonthlyRisk>
                  <service>
                     <code>61001</code>
                     <customerPermission>0</customerPermission>
                     <description>خرید شارژ با حساب بانک سپه</description>
                     <serviceType>0</serviceType>
                  </service>
                  <status>true</status>
               </bankLimitation>
               <payLimitDaily>999999999999999</payLimitDaily>
               <payLimitMonthly>999999999999999</payLimitMonthly>
            </limitationAccountList>";
        }

    }

}

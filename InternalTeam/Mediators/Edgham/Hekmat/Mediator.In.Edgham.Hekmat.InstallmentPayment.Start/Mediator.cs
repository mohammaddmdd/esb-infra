using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.In.Edgham.Hekmat.InstallmentPayment.Start.Model;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Edgham.Hekmat.InstallmentPayment.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = await dispatcherMessage.DeserializeBody<RequestModel>();
                CreateIssueDocModel(requestModel, dispatcherMessage, logger);
                SetHekmatData(dispatcherMessage,requestModel.BankName);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        private static void SetHekmatData(DispatcherMessage dispatcherMessage, string bankName)
        {
            dispatcherMessage.SetExtraValue("BankName", bankName);
            dispatcherMessage.SetExtraValue("YaghoutCustomerNumber", dispatcherMessage.ApiOptions["HekmatCustomerNumber"]);
            dispatcherMessage.SetExtraValue("YaghoutCustomerDepositNumber", dispatcherMessage.ApiOptions["HekmatCustomerDepositNumber"]);
            dispatcherMessage.SetExtraValue("YaghoutUserName", dispatcherMessage.ApiOptions["HekmatUserName"]);
            dispatcherMessage.SetExtraValue("YaghoutPassword", dispatcherMessage.ApiOptions["HekmatPassword"]);
            dispatcherMessage.SetExtraValue("TransactionKind", TransactionKind.HekmatInstallmentPayment);
        }

        private void CreateIssueDocModel(RequestModel requestModel, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var issueModel = new IssueDocumentModel
            {
                TransactionId = requestModel.TransactionId,
                DocumentTitle = "پرداخت تسهیلات حکمت ایرانیان",
                DocumentItem = new List<DocumentItem>
                {
                   AddDebtorData(requestModel),
                   AddCreditorData(dispatcherMessage,requestModel,logger),
                }
            };
            dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToJson());
        }

        private DocumentItem AddDebtorData(RequestModel requestModel)
        {
            long.TryParse(requestModel.Amount, out long amount);
            var documentItemTypeName = requestModel.SourceDepositType.GetDocumentName();

            return new DocumentItem
            {
                Comment = $@"برداشت وجه از {documentItemTypeName} به شماره {requestModel.SourceDepositNumber} به مبلغ {requestModel.Amount:N0}ريال جهت پرداخت تسهیلات ",
                AccountNumber = requestModel.SourceDepositNumber,
                Amount = amount,
                IsDeptor = true,
                DocumentItemType = requestModel.SourceDepositType.ToUpper(),
                SystemMetaData = requestModel.SystemMetaData
            };
        }

        private DocumentItem AddCreditorData(DispatcherMessage dispatcherMessage, RequestModel requestModel, ILogger logger)
        {
            var accountType = dispatcherMessage.ApiOptions["HekmatEscrowAccountType"];
            var accountNumber = dispatcherMessage.ApiOptions["HekmatEscrowAccountNumber"];

            var documentItemTypeName = accountType?.GetDocumentName();
            var sourceDocumentItemTypeName = requestModel.SourceDepositType.GetDocumentName();
            long.TryParse(requestModel.Amount, out long amount);

            return new DocumentItem
            {
                Comment = $@"برداشت وجه از {sourceDocumentItemTypeName} به شماره {requestModel.SourceDepositNumber} به مبلغ {requestModel.Amount:N0}ريال و واریز به {documentItemTypeName} به شماره {accountNumber} به مبلغ {requestModel.Amount:N0}ريال جهت پرداخت تسهیلات ",
                AccountNumber = accountNumber,
                Amount = amount,
                BranchCode = GetBrachCode(requestModel.BranchCode),
                IsDeptor = false,
                DocumentItemType = accountType?.ToUpper(),
            };
        }

        private string GetBrachCode(string branchCode)
        {
            if (HekmatBranchCodeMapping.ContainsKey(branchCode))
                return HekmatBranchCodeMapping[branchCode];
            else
                throw new MediatorException("BranchCode not found", 1138);
        }

        public Dictionary<string, string> HekmatBranchCodeMapping = new Dictionary<string, string>
        {
            //old -- new
          {"1099" , "8000"},
          {"1101" , "8001"},
          {"1104" , "8005"},
          {"1105" , "8006"},
          {"1107" , "8008"},
          {"1109" , "630"},
          {"1111" , "8012"},
          {"1112" , "8014"},
          {"1113" , "8015"},
          {"1114" , "8016"},
          {"1116" , "8018"},
          {"1201" , "8019"},
          {"1202" , "8020"},
          {"1204" , "8021"},
          {"1205" , "8022"},
          {"1206" , "8024"},
          {"1208" , "8025"},
          {"1209" , "8026"},
          {"1212" , "1509"},
          {"1214" , "8029"},
          {"1301" , "8034"},
          {"1303" , "8036"},
          {"1305" , "94"},
          {"1307" , "112"},
          {"1308" , "8041"},
          {"1309" , "8042"},
          {"1310" , "8044"},
          {"1311" , "5282"},
          {"1312" , "8046"},
          {"1313" , "8047"},
          {"1401" , "8048"},
          {"1403" , "8050"},
          {"1405" , "8051"},
          {"1406" , "8052"},
          {"1407" , "8054"},
          {"1408" , "8055"},
          {"1501" , "5658"},
          {"1502" , "7265"},
          {"1503" , "1631"},
          {"1504" , "8059"},
          {"1506" , "5550"},
          {"1507" , "8059"},
          {"1509" , "1717"},
          {"1602" , "69"},
          {"1603" , "8068"},
          {"1604" , "8069"},
          {"1606" , "8070"},
          {"1701" , "8071"},
          {"1705" , "8076"},
          {"1707" , "8078"},
          {"1708" , "8079"},
          {"1709" , "8080"},
          {"1711" , "5632"},
          {"1712" , "8084"},
          {"1713" , "8085"},
          {"1801" , "8086"},
          {"1802" , "8087"},
          {"1803" , "8088"},
          {"1804" , "8089"},
          {"1805" , "8090"},
          {"1807" , "8092"},
          {"1809" , "5354"},
          {"1901" , "8096"},
          {"1902" , "8097"},
          {"1903" , "8098"},
          {"1904" , "8099"},
          {"1905" , "8100"},
          {"1906" , "8101"},
          {"1908" , "8102"},
          {"1910" , "8104"},
          {"1911" , "8105"},
          {"1912" , "645"},
          {"2001" , "8107"},
          {"2002" , "8108"},
          {"2003" , "8109"},
          {"2004" , "8110"},
          {"2005" , "8111"},
          {"2006" , "8112"},
          {"2007" , "7232"},
          {"2009" , "47"},
          {"2011" , "8116"},
          {"2012" , "8117"},
          {"2101" , "8118"},
          {"2102" , "8119"},
          {"2104" , "8121"},
          {"2105" , "8122"},
          {"2106" , "8124"},
          {"2107" , "5128"},
          {"2108" , "35"},
          {"2201" , "8127"},
          {"2205" , "8130"},
          {"2206" , "8131"},
          {"2207" , "8132"},
          {"2208" , "8134"},
          {"1" , "8022"},
          {"1115" , "8005"},
          {"100" , "8022"},
          {"1110" , "8015"},
          {"1102" , "8016"},
          {"101" , "8022"},
          {"102" , "8022"},
          {"1402" , "8048"},
          {"1210" , "8019"},
          {"110" , "8021"},
          {"1216" , "8020"},
          {"200" , "8022"},
          {"201" , "8022"},
          {"1217" , "1509"},
          {"1103" , "8029"},
          {"1302" , "8034"},
          {"1306" , "8034"},
          {"1304" , "8036"},
          {"202" , "8000"},
          {"1505" , "8059"},
          {"1508" , "8059"},
          {"203" , "8022"},
          {"204" , "8118"},
          {"205" , "8034"},
          {"1703" , "8071"},
          {"206" , "8059"},
          {"207" , "8088"},
          {"1710" , "8076"},
          {"208" , "8127"},
          {"209" , "8069"},
          {"210" , "8071"},
          {"211" , "8096"},
          {"212" , "8055"},
          {"2202" , "8127"},
          {"213" , "8107"},
          {"214" , "8005"},
          {"2209" , "8134"},
          {"300" , "8022"},
          {"301" , "8022"},
          {"302" , "8022"},
          {"303" , "8022"},
          {"1106" , "8008"},
          {"1108" , "8018"},
          {"1203" , "8020"},
          {"1207" , "8026"},
          {"1211" , "8016"},
          {"1213" , "8024"},
          {"1215" , "8000"},
          {"1400" , "8055"},
          {"1404" , "8055"},
          {"1500" , "8059"},
          {"1601" , "8069"},
          {"1605" , "8069"},
          {"1700" , "8071"},
          {"1702" , "8071"},
          {"1704" , "8071"},
          {"1706" , "8071"},
          {"1800" , "8088"},
          {"1806" , "8092"},
          {"1808" , "8092"},
          {"1907" , "8098"},
          {"1909" , "8096"},
          {"2000" , "8107"},
          {"2010" , "47"},
          {"2100" , "8118"},
          {"2103" , "8118"},
          {"2200" , "8127"},
          {"2203" , "8127"},
          {"2204" , "8127"},
        };

    }
}
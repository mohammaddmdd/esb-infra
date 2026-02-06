using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Entities;
using Microsoft.Extensions.Logging;

namespace Mediator.Ard.DoArdPayment
{
    class DestinationAccountsPaymentV2 : IDoArdPayment
    {
        public async Task<string> GenerateEndPointRequest(IRequestManager requestManager, ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerArdUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerArdPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var sourceComment = $"برداشت مبلغ {invoice.Amount} ریال از {invoice.SrcAccNo.GetDocumentType().faName} {invoice.SrcAccNo}{(string.IsNullOrWhiteSpace(invoice.SourceComment) ? "" : " - " + invoice.SourceComment)} - درگاه پرداخت سپه";
            var destComment = string.Join("#", invoice.DocumentItemList.Select(d => $"واریز مبلغ {d.Amount} ريال از {invoice.SrcAccNo.GetDocumentType().faName} {invoice.SrcAccNo} به {d.DestinationAccountNumber.GetDocumentType().faName} {d.DestinationAccountNumber}{(string.IsNullOrWhiteSpace(d.DestinationComment) ? "" : " - " + d.DestinationComment)}"));
            var items = string.Join("#", invoice.DocumentItemList.Select(d => $"{d.DestinationAccountNumber.GetDocumentType().docType},{d.DestinationAccountNumber},false,{d.Amount}"));
            var itemTransferMoneyBillNumber = "*" + invoice.PaymentId + "#" + string.Join("#", invoice.DocumentItemList.Select(a => "*" + a.PaymentId));

            var query = $@"
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{invoice.TransactionId}"">
                            <request no=""1"">
                                <parameter key=""comment"" value=""سند خرید درگاه پرداخت اینترنتی سپه"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*"" type=""constant""/>
                                <parameter key=""itemTransferMoneyBillNumber"" value=""{itemTransferMoneyBillNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{invoice.SrcAccNo.GetDocumentType().docType},{invoice.SrcAccNo},true,{invoice.Amount}#{items}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{sourceComment}#{destComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{GenerateDocumentExtraInfo(invoice, invoice.DocumentItemList, dispatcherMessage, logger)}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

            return query;
        }

        private static string GenerateDocumentExtraInfo(ArdPaymentInvoiceModel invoice, List<ArdPaymentDocumentItem> documentItems, DispatcherMessage dispatcherMessage, ILogger logger)
        {

            var documentItemExtraInfo = new StringBuilder();

            FillExtra(invoice, "ESB-In-DocumentItem-SystemMetaDataSourceExtraValues", documentItems.FirstOrDefault().PaymentId, dispatcherMessage, documentItemExtraInfo, false, logger, "ESB-In-DocumentItem-SystemMetaData-SourceExtraValues-MandetoryKeys", 0);
            int keyIndex = 1;
            foreach (var item in documentItems)
            {
                FillExtra(invoice, "ESB-In-DocumentItem-SystemMetaDataDestinationExtraValues", item.PaymentId, dispatcherMessage, documentItemExtraInfo, true, logger, "ESB-In-DocumentItem-SystemMetaData-DestExtraValues-MandetoryKeys", keyIndex, item);
                keyIndex++;
            }
            return documentItemExtraInfo.ToString().TrimEnd('#');
        }

        private static void FillExtra(ArdPaymentInvoiceModel invoice, string staticValueName, string paymentId, DispatcherMessage dispatcherMessage, StringBuilder documentItemExtraInfo, bool isDes, ILogger logger, string apiOption, int keyIndex, ArdPaymentDocumentItem item =null)
        {
            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{paymentId}',");
            systemMetaData.Append("'gateType':'Esb',");

            var mainSystemMetaItems = new Dictionary<string, string>();
            mainSystemMetaItems.TryAdd("'TrxTerminalIp'", @$"'{dispatcherMessage.ClientIp}'");

            if (!isDes)
                mainSystemMetaItems.TryAdd($"'TrxSrcToolId'", @$"'{invoice.SrcAccNo}'");
            else
                mainSystemMetaItems.TryAdd($"'TrxDestToolId'", @$"'{item.DestinationAccountNumber}'");

            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                mainSystemMetaItems.TryAdd($"'TrxClientId'", @$"'{dispatcherMessage.Client.ApiKey}'");
                mainSystemMetaItems.TryAdd($"'TrxClientName'", @$"'{dispatcherMessage.Client.Name}'");
            }
            GetExtraValuesFromStaticValue(staticValueName, dispatcherMessage, mainSystemMetaItems);
            systemMetaData.Append("'Main_Sys_Meta_Data':" + mainSystemMetaItems.ToJson().Replace("\"", ""));

            documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{{systemMetaData.ToString()}}}}}#");
            
            CommonHelper.CheckMissedExtraInfos(dispatcherMessage, logger, systemMetaData, mainSystemMetaItems, apiOption, keyIndex);
        }

        private static void GetExtraValuesFromStaticValue(string staticValueName, DispatcherMessage dispatcherMessage, Dictionary<string, string> mainSystemMetaItems)
        {
            var hasDocumentItemExtraValues = dispatcherMessage.StaticValues.TryGetValue(staticValueName, out var extraValue);
            if (hasDocumentItemExtraValues && !string.IsNullOrEmpty(extraValue))
            {
                var documentItemExtraValues = extraValue.Split(",");
                foreach (var docItem in documentItemExtraValues)
                {
                    var key = docItem.Split(":").FirstOrDefault();
                    key = $"'{key}'";
                    var value = docItem.Split(":").LastOrDefault();
                    value = $"'{value}'";
                    mainSystemMetaItems.TryAdd($"{key}", $"{value}");
                }
            }
        }

    }
}

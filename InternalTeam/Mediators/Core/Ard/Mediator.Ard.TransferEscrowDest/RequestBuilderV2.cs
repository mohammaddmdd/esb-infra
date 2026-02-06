using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ard.TransferEscrowDest
{
    public class RequestBuilderV2 : IRequestBuilder
    {
        public async Task<string> GenerateEndPointRequest(IRequestManager requestManager, ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerArdUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerArdPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var comment = string.Join("#",
                invoice.DocumentItemList
                    .Select(d => $"برداشت مبلغ {d.Amount} ريال از {d.EscrowAccountNumber.GetDocumentType().faName} {d.EscrowAccountNumber} جهت واریز به {d.DestinationAccountNumber.GetDocumentType().faName} {d.DestinationAccountNumber}{(string.IsNullOrWhiteSpace(d.EscrowComment) ? "" : " - " + d.EscrowComment)}"
                                 + "#" +
                                 $"واریز مبلغ {d.Amount} ريال  از {d.EscrowAccountNumber.GetDocumentType().faName} {d.EscrowAccountNumber} به {d.DestinationAccountNumber.GetDocumentType().faName} {d.DestinationAccountNumber}{(string.IsNullOrWhiteSpace(d.DestinationComment) ? "" : " - " + d.DestinationComment)}"));


            var docItems = string.Join("#",
                invoice.DocumentItemList
                    .Select(d => $"{d.EscrowAccountNumber.GetDocumentType().docType},{d.EscrowAccountNumber},true,{d.Amount}"
                                 + "#" +
                                 $"{d.DestinationAccountNumber.GetDocumentType().docType},{d.DestinationAccountNumber},false,{d.Amount}"));



            var itemTransferMoneyBillNumber = string.Join("#",
                invoice.DocumentItemList.Select(a => "*" + a.PaymentId + "#" + "*" + a.PaymentId));

            var xmlRequest = $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{invoice.TransactionId}"">
                            <request no=""1"">
                                <parameter key=""comment"" value=""سند خرید درگاه پرداخت اینترنتی سپه"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*"" type=""constant""/>
                                <parameter key=""itemTransferMoneyBillNumber"" value=""{itemTransferMoneyBillNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{docItems}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{comment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(invoice, dispatcherMessage, logger)}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

            return xmlRequest;
        }
        private string DocumentItemExtraInfo(ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, ILogger logger)
        {

            if (invoice.DocumentItemList == null || !invoice.DocumentItemList.Any())
            {
                return $"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{'gateType':'Esb'}}}}";
            }

            var documentItemExtraInfo = new StringBuilder();

            FillExtra("ESB-In-DocumentItem-SystemMetaDataSourceExtraValues", invoice, dispatcherMessage, documentItemExtraInfo, false, logger, "ESB-In-DocumentItem-SystemMetaData-SourceExtraValues-MandetoryKeys", 0);
            FillExtra("ESB-In-DocumentItem-SystemMetaDataDestinationExtraValues", invoice, dispatcherMessage, documentItemExtraInfo, true, logger, "ESB-In-DocumentItem-SystemMetaData-DestExtraValues-MandetoryKeys", 1);

            return documentItemExtraInfo.ToString().TrimEnd('#');
        }

        private static void FillExtra(string staticValueName,ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, StringBuilder documentItemExtraInfo, bool isDes, ILogger logger, string apiOption, int keyIndex)
        {
            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{invoice.DocumentItemList.FirstOrDefault().PaymentId}',");
            systemMetaData.Append("'gateType':'Esb',");
            systemMetaData.Append($"'trxTerminal.ip':'{dispatcherMessage.ClientIp}'");

            var mainSystemMetaItems = new Dictionary<string, string>();
            mainSystemMetaItems.TryAdd("'TrxTerminalIp'", @$"'{dispatcherMessage.ClientIp}'");

            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                mainSystemMetaItems.TryAdd($"'TrxClientId'", @$"'{dispatcherMessage.Client.ApiKey}'");
                mainSystemMetaItems.TryAdd($"'TrxClientName'", @$"'{dispatcherMessage.Client.Name}'");
            }

            if (!isDes)
                mainSystemMetaItems.TryAdd($"'TrxSrcToolId'", @$"'{invoice.EscrowAccNo}'");
            else
                mainSystemMetaItems.TryAdd($"'TrxDestToolId'", @$"'{invoice.DocumentItemList.Select(d=> d.DestinationAccountNumber).FirstOrDefault()}'");

            GetExtraValuesFromStaticValue(staticValueName, dispatcherMessage, mainSystemMetaItems);
            systemMetaData.Append(",'Main_Sys_Meta_Data':" + mainSystemMetaItems.ToJson().Replace("\"", ""));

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

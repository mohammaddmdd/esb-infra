using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

namespace Mediator.Ard.TransferEscrowDest
{
    public class RequestBuilderV1 : IRequestBuilder
    {
        public async Task<string> GenerateEndPointRequest(IRequestManager requestManager, ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerArdUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerArdPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var destAccList = invoice.DestAccList.JsonDeserialize<List<DestinationAccountInformation>>();
            var sourceComment = $"برداشت مبلغ {invoice.Amount} ریال از {invoice.EscrowAccNo.GetDocumentType().faName} {invoice.EscrowAccNo}{(string.IsNullOrWhiteSpace(invoice.EscrowComment) ? "" : " - " + invoice.EscrowComment)} - درگاه پرداخت سپه";
            var destComment = string.Join("#", destAccList.Select(d => $"واریز مبلغ {d.Amount} ريال از {invoice.EscrowAccNo.GetDocumentType().faName} {invoice.EscrowAccNo} به {d.AccountNumber.GetDocumentType().faName} {d.AccountNumber}{(string.IsNullOrWhiteSpace(d.DestinationComment) ? "" : " - " + d.DestinationComment)}"));
            var items = string.Join("#", destAccList.Select(d => $"{d.AccountNumber.GetDocumentType().docType},{d.AccountNumber},false,{d.Amount}"));



            var xmlRequest = $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{invoice.TransactionId}"">
                            <request no=""1"">
                                <parameter key=""comment"" value=""سند خرید درگاه پرداخت اینترنتی سپه"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*{invoice.SecondPaymentId}"" type=""constant""/>
                                <parameter key=""item"" value=""{invoice.EscrowAccNo.GetDocumentType().docType},{invoice.EscrowAccNo},true,{invoice.Amount}#{items}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{sourceComment}#{destComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(invoice, logger, destAccList, dispatcherMessage)}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

            return xmlRequest;
        }

        private string DocumentItemExtraInfo(ArdPaymentInvoiceModel invoice, ILogger logger, List<DestinationAccountInformation> destAccList, DispatcherMessage dispatcherMessage)
        {

            if (destAccList == null || !destAccList.Any())
            {
                return $"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{'gateType':'Esb'}}}}";
            }

            var documentItemExtraInfo = new StringBuilder();

            FillExtra("ESB-In-DocumentItem-SystemMetaDataSourceExtraValues", invoice, dispatcherMessage, documentItemExtraInfo, false, "", logger, "ESB-In-DocumentItem-SystemMetaData-SourceExtraValues-MandetoryKeys", 0);
            int keyIndex = 1;
            foreach (var item in destAccList)
            {
                FillExtra("ESB-In-DocumentItem-SystemMetaDataDestinationExtraValues", invoice, dispatcherMessage, documentItemExtraInfo, true, item.AccountNumber, logger, "ESB-In-DocumentItem-SystemMetaData-DestExtraValues-MandetoryKeys", keyIndex);
                keyIndex++;
            }

            return documentItemExtraInfo.ToString().TrimEnd('#');
        }

        private static void FillExtra(string staticValueName, ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, StringBuilder documentItemExtraInfo, bool isDes,string desAccountNumber, ILogger logger, string apiOption, int keyIndex)
        {
            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{invoice.SecondPaymentId}',");
            systemMetaData.Append("'gateType':'Esb',");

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
                mainSystemMetaItems.TryAdd($"'TrxDestToolId'", @$"'{desAccountNumber}'");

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

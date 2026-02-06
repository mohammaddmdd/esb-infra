using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Microsoft.Extensions.Logging;
using Serilog.Core;

namespace Mediator.Ard.DoArdPayment
{
    class DestinationAccountsPayment : IDoArdPayment
    {
        public async Task<string> GenerateEndPointRequest(IRequestManager requestManager, ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerArdUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerArdPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var destAccList = invoice.DestAccList.JsonDeserialize<List<DestinationAccountInformation>>();

            var sourceComment = $"برداشت مبلغ {invoice.Amount} ریال از {invoice.SrcAccNo.GetDocumentType().faName} {invoice.SrcAccNo}{(string.IsNullOrWhiteSpace(invoice.SourceComment) ? "" : " - " + invoice.SourceComment)} - درگاه پرداخت سپه";
            var destComment = string.Join("#", destAccList.Select(d => $"واریز مبلغ {d.Amount} ريال از {invoice.SrcAccNo.GetDocumentType().faName} {invoice.SrcAccNo} به {d.AccountNumber.GetDocumentType().faName} {d.AccountNumber}{(string.IsNullOrWhiteSpace(d.DestinationComment) ? "" : " - " + d.DestinationComment)}"));
            var items = string.Join("#", destAccList.Select(d => $"{d.AccountNumber.GetDocumentType().docType},{d.AccountNumber},false,{d.Amount}"));

            var query = $@"
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{invoice.TransactionId}"">
                            <request no=""1"">
                                <parameter key=""comment"" value=""سند خرید درگاه پرداخت اینترنتی سپه"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*{invoice.PaymentId}"" type=""constant""/>
                                <parameter key=""item"" value=""{invoice.SrcAccNo.GetDocumentType().docType},{invoice.SrcAccNo},true,{invoice.Amount}#{items}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{sourceComment}#{destComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{GenerateDocumentExtraInfo(invoice, destAccList, dispatcherMessage, logger)}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

            return query;
        }

        private static string GenerateDocumentExtraInfo(ArdPaymentInvoiceModel invoice, List<DestinationAccountInformation> destinations, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var documentItemExtraInfo = new StringBuilder();
            FillExtra(invoice, "ESB-In-DocumentItem-SystemMetaDataSourceExtraValues", dispatcherMessage, documentItemExtraInfo, false, logger, "ESB-In-DocumentItem-SystemMetaData-SourceExtraValues-MandetoryKeys", 0);
            var keyIndex = 1;
            foreach (var dest in destinations)
            {
                FillExtra(invoice, "ESB-In-DocumentItem-SystemMetaDataDestinationExtraValues", dispatcherMessage, documentItemExtraInfo, true, logger, "ESB-In-DocumentItem-SystemMetaData-DestExtraValues-MandetoryKeys", keyIndex , dest);
                keyIndex++;
            }

            return documentItemExtraInfo.ToString().TrimEnd('#');
        }
        
        private static void FillExtra(ArdPaymentInvoiceModel invoice, string staticValueName, DispatcherMessage dispatcherMessage, StringBuilder documentItemExtraInfo, bool isDes, ILogger logger, string apiOption, int keyIndex, DestinationAccountInformation item =null)
        {
            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{invoice.PaymentId}',");
            systemMetaData.Append("'gateType':'Esb',");

            var mainSystemMetaItems = new Dictionary<string, string>();
            mainSystemMetaItems.TryAdd("'TrxTerminalIp'", @$"'{dispatcherMessage.ClientIp}'");

            if (!isDes)
                mainSystemMetaItems.TryAdd($"'TrxSrcToolId'", @$"'{invoice.SrcAccNo}'");
            else
                mainSystemMetaItems.TryAdd($"'TrxDestToolId'", @$"'{item.AccountNumber}'");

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






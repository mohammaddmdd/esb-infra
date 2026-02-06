using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchPayaDetails.Models
{
    public class OutputRequestModel
    {
        public static void GenerateXmlRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var commingFromInquiry = dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry");
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""search-ach-service-details"" transactionId="""">
                            <parameter key=""depositNumber"" value=""{requestItem?.SourceDepositNumberOrIban}"" type=""constant""/>
                            <parameter key=""endNew"" value=""{requestItem?.TransactionNumber}"" type=""constant""/>
                            <parameter key=""fromDate"" value=""{(commingFromInquiry ? string.Empty : requestItem?.FromDate)}"" type=""constant""/>
                            <parameter key=""toDate"" value=""{(commingFromInquiry ? string.Empty : requestItem?.ToDate)}"" type=""constant""/>
                            <parameter key=""fromTXDate"" value=""{(commingFromInquiry ? requestItem?.FromDate : requestItem?.FromTransactionDate)}"" type=""constant""/>
                            <parameter key=""toTXDate"" value=""{(commingFromInquiry ? requestItem?.ToDate : requestItem?.ToTransactionDate)}"" type=""constant""/>
                            <parameter key=""status"" value=""{requestItem?.Status}"" type=""constant""/>
                            <parameter key=""amountFrom"" value=""{requestItem?.FromAmount}"" type=""constant""/>
                            <parameter key=""amountTo"" value=""{requestItem?.ToAmount}"" type=""constant""/>
                            <parameter key=""accsheb"" value=""{requestItem?.DestinationIban}"" type=""constant""/>
                            <parameter key=""bankerId"" value=""{requestItem?.BankerId}"" type=""constant""/>
                            <parameter key=""bank"" value=""{requestItem?.Bank}"" type=""constant""/>
                            <parameter key=""fileUniqueIdentifier"" value=""{requestItem?.FileUniqueIdentifier}"" type=""constant""/>
                            <parameter key=""firstIndex"" value=""{requestItem?.FirstResult}"" type=""constant""/>
                            <parameter key=""maxCount"" value=""{requestItem?.MaxResult}"" type=""constant""/>
                            <parameter key=""accFullName"" value=""{requestItem?.ReceiverFirstName} {requestItem.ReceiverLastName}"" type=""constant""/>
                            <parameter key=""branch"" value=""{requestItem?.BranchCode}"" type=""constant""/>
                            <parameter key=""transactionId"" value=""{requestItem?.TransactionId}"" type=""constant""/>
                            <parameter key=""transferMoneyBillNumber"" value=""{requestItem?.TransferMoneyBillNumber}"" type=""constant""/>
                            <parameter key=""fromTime"" value=""{requestItem?.FromTime}"" type=""constant""/>
                            <parameter key=""toTime"" value=""{requestItem?.ToTime}"" type=""constant""/>
                        </usecase>
                        </usecases>
                        </list>";
        }
    }
}

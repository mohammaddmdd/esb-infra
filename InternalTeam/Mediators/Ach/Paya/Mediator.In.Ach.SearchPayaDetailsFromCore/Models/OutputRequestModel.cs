using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Ach.SearchPayaDetailsFromCore.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var commingFromInquiry = dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry");
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""search-ach-service-details"" transactionId="""">
                                    <parameter key=""depositNumber"" value=""{inputRequestModel.SourceDepositNumberOrIban}"" type=""constant""/>
                                    <parameter key=""endNew"" value=""{inputRequestModel.TransactionNumber}"" type=""constant""/>
                                    <parameter key=""fromDate"" value=""{(commingFromInquiry ? string.Empty : inputRequestModel.FromDate)}"" type=""constant""/>
                                    <parameter key=""toDate"" value=""{(commingFromInquiry ? string.Empty : inputRequestModel.ToDate)}"" type=""constant""/>
                                    <parameter key=""fromTXDate"" value=""{(commingFromInquiry ? inputRequestModel.FromDate : inputRequestModel.FromTransactionDate)}"" type=""constant""/>
                                    <parameter key=""toTXDate"" value=""{(commingFromInquiry ? inputRequestModel.ToDate : inputRequestModel.ToTransactionDate)}"" type=""constant""/>
                                    <parameter key=""status"" value=""{inputRequestModel.Status}"" type=""constant""/>
                                    <parameter key=""amountFrom"" value=""{inputRequestModel.FromAmount}"" type=""constant""/>
                                    <parameter key=""amountTo"" value=""{inputRequestModel.ToAmount}"" type=""constant""/>
                                    <parameter key=""accsheb"" value=""{inputRequestModel.DestinationIban}"" type=""constant""/>
                                    <parameter key=""bankerId"" value=""{inputRequestModel.BankerId}"" type=""constant""/>
                                    <parameter key=""bank"" value=""{inputRequestModel.Bank}"" type=""constant""/>
                                    <parameter key=""fileUniqueIdentifier"" value=""{inputRequestModel.FileUniqueIdentifier}"" type=""constant""/>
                                    <parameter key=""firstIndex"" value=""{inputRequestModel.FirstResult}"" type=""constant""/>
                                    <parameter key=""maxCount"" value=""{inputRequestModel.MaxResult}"" type=""constant""/>
                                    <parameter key=""accFullName"" value=""{inputRequestModel.ReceiverFirstName} {inputRequestModel.ReceiverLastName}"" type=""constant""/>
                                    <parameter key=""branch"" value=""{inputRequestModel.BranchCode}"" type=""constant""/>
                                    <parameter key=""transactionId"" value=""{inputRequestModel.TransactionId}"" type=""constant""/>
                                    <parameter key=""transferMoneyBillNumber"" value=""{inputRequestModel.TransferMoneyBillNumber}"" type=""constant""/>
                                    <parameter key=""fromTime"" value=""{inputRequestModel.FromTime}"" type=""constant""/>
                                    <parameter key=""toTime"" value=""{inputRequestModel.ToTime}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
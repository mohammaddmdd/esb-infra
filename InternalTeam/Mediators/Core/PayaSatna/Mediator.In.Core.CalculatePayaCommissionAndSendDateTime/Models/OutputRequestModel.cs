using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CalculatePayaCommissionAndSendDateTime.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""calculate-ach-commission-and-send-date-time"" {SetTransactionId(inputRequestModel.TransactionId)}>
            <parameter key=""creationDate"" value=""{inputRequestModel.CreationDate}"" type=""constant""/>
            <parameter key=""creationTime"" value=""{inputRequestModel.CreationTime}"" type=""constant""/>
            <parameter key=""fileContent"" value=""{inputRequestModel.FileContent}"" type=""constant""/>
            <parameter key=""amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
            <parameter key=""destBankCode"" value=""{inputRequestModel.DestBankCode}"" type=""constant""/>
            <parameter key=""isGroupCt"" value=""{inputRequestModel.IsGroupCt}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
        private static string SetTransactionId(string transactionId)
        {
            if (!string.IsNullOrEmpty(transactionId))
                return $@"transactionId=""{transactionId}""";
            return null;
        }
    }
}

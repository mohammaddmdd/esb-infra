using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CalculatePayaCommission.Models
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
        <usecase name= ""calculate-ach-commission-from-outer-service"" transactionId=""{inputRequestModel.TransactionId}"">
            <parameter key=""fileContent"" value = ""{ inputRequestModel.FileContent}""/>
            <parameter key=""amount"" value=""{inputRequestModel.Amount}""/>
            <parameter key=""destBankCode"" value=""{inputRequestModel.DestBankCode}""/>
            <parameter key=""isGroupCt"" value=""{inputRequestModel.IsGroupCt}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

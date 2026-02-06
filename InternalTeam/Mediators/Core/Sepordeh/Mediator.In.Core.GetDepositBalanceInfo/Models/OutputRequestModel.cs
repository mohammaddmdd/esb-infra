using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetDepositBalanceInfo.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""get-deposit-balance-info"">
                            <parameter key=""iban"" value=""{inputRequest.Iban}"" type=""constant""/>
                            <parameter key=""customerId"" value=""{inputRequest.NationalCode}"" type=""constant""/>
                            </usecase>
                            </usecases>
                             </list>";
        }
    }
}

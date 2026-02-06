using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.PrintLoanContract.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""print-loan-contract"">
            <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
            <parameter key=""templateCode"" value=""{inputRequestModel.TemplateCode}""/>
            <parameter key=""agentPersonnelCode"" value=""{inputRequestModel.AgentPersonnelCode}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

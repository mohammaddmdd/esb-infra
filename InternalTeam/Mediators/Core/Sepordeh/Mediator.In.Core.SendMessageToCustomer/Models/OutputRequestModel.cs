using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SendMessageToCustomer.Models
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
        <usecase name=""send-message-to-customer"">
            <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
            <parameter key=""message"" value=""{inputRequest.Message}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.LoadReasonForBlackList.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
<usecases username=""{username}"" password=""{password}"" ip=""{ip}""  currentBranch=""{currentBranch}"" addressmode=""relative""
          basedir=""/resources/initialization"">
    <usecase pattern=""pattern/customer/load-black-list-reason.txt"" subsystem=""customer""
             name=""load-black-list-reason"">
        <request no=""1"">

        </request>
    </usecase>
</usecases>
</list>";

        }
    }
}

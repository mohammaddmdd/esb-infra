using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ReleaseAssuranceUsage.Models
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
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" >
        <usecase name=""release-assuranceUsage"">
            <parameter key=""identifier"" value=""{inputRequestModel.Identifier}"" />
            <parameter key=""assuranceSerial"" value=""{inputRequestModel.AssuranceSerial}"" />
            <parameter key=""system"" value=""{inputRequestModel.System}"" />
        </usecase>
    </usecases>
</list>";
        }
    }
}

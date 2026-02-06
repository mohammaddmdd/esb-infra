using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddAssuranceToIlcCreditService.Models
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
        <usecase name=""add-assurance-to-ilc-credit-service"">
            <parameter key=""creditNumber"" value=""{inputRequestModel.CreditNumber}""/>
            <parameter key=""usedCost"" value=""{inputRequestModel.UsedCost}""/>
            <parameter key=""assuranceSerial"" value=""{inputRequestModel.AssuranceSerial}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

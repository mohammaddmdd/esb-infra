using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddSanctionToIlcCreditService.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""add-sanction-to-ilcCredit-service"">
            <parameter key=""creditNumber"" value=""{inputRequest.CreditNumber}""/>
            <parameter key=""amount"" value=""{inputRequest.Amount}""/>
            <parameter key=""duration"" value=""{inputRequest.Duration}""/>
            <parameter key=""sanctionDuration"" value=""{inputRequest.SanctionDuration}""/>
            <parameter key=""description"" value=""{inputRequest.Description}""/>
            <parameter key=""preferedRate"" value=""{inputRequest.PreferedRate}""/>
            <parameter key=""approvalReference"" value=""{inputRequest.ApprovalReference}""/>
            <parameter key=""assuranceTypeId"" value=""{inputRequest.AssuranceTypeId}""/>
            <parameter key=""assuranceTypeDescription"" value=""{inputRequest.AssuranceTypeDescription}""/>
            <parameter key=""assuranceTypePercent"" value=""{inputRequest.AssuranceTypePercent}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Core.UpdateLoanFileInPayment.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var ThirdPartyDepositNumbers = inputRequest.ThirdPartyDepositNumbers != null && inputRequest.ThirdPartyDepositNumbers.Any() ? string.Join("#", inputRequest.ThirdPartyDepositNumbers) : "";

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""update-loanFile-in-payment-state"">
            <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}""/>
            <parameter key=""description"" value=""{inputRequest.Description}""/>
            <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}""/>
            <parameter key=""grantDepositNumber"" value=""{inputRequest.GrantDepositNumber}""/>
            <parameter key=""subsidyDepositNumber"" value=""{inputRequest.SubsidyDepositNumber}""/>
            <parameter key=""thirdPartyDepositNumbers"" value=""{ThirdPartyDepositNumbers}""/>
            <parameter key=""credibilityRank"" value=""{inputRequest.CredibilityRank}""/>
            <parameter key="" citycode"" value=""{inputRequest.CityCode}""/>
            <parameter key=""receiveTarget"" value=""{inputRequest.ReceiveTarget}""/>
            <parameter key=""useType"" value=""{inputRequest.UseType}""/>
            <parameter key=""economicalSectionCode"" value=""{inputRequest.EconomicalSectionCode}""/>
            <parameter key=""subEconomicalSectionCode"" value=""{inputRequest.SubEconomicalSectionCode}""/>
            <parameter key=""exceptionCode"" value=""{inputRequest.ExceptionCode}""/>
            <parameter key=""inquiryNumber"" value=""{inputRequest.InquiryNumber}""/>
            <parameter key=""governmentGuaranteeNumber"" value=""{inputRequest.GovernmentGuaranteeNumber}""/>
            <parameter key=""renewFileNumber"" value=""{inputRequest.RenewFileNumber}""/>
        </usecase>
    </usecases>
</list> ";
        }
    }
}

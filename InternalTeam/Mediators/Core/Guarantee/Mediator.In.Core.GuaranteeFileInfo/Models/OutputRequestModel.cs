using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.GuaranteeFileInfo.Models
{
    public class OutputRequest
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
<usecase name=""guarantee-file-issue-demand-contract-extra-info-service"">
<parameter value=""{inputRequest.GuaranteeTypeCode}"" key=""guaranteeTypeCode""/>
<parameter value=""{inputRequest.GrantConditionTitle}"" key=""grantConditionTitle""/>
<parameter value=""{inputRequest.MainCustomerNumber}"" key=""mainCustomerNumber""/>
<parameter value=""{inputRequest.CustomerNumbers}"" key=""customerNumbers""/>
<parameter value=""{inputRequest.Cost}"" key=""cost""/>
<parameter value=""{inputRequest.CashPercentage}"" key=""cashPercentage""/>
<parameter value=""{inputRequest.Duration}"" key=""duration""/>
<parameter value=""{inputRequest.EconomicalSectionId}"" key=""economicalSectionId""/>
<parameter value=""{inputRequest.CurrencySwiftCode}"" key=""currencySwiftCode""/>
<parameter value=""{inputRequest.CashDepositCurrencySwiftCode}"" key=""cashDepositCurrencySwiftCode""/>
<parameter value=""{inputRequest.MainCustomerDepositNumber}"" key=""mainCustomerDepositNumber""/>
 {AddOptionalTags(inputRequest)}
<parameter value=""{inputRequest.GracePeriod}"" key=""gracePeriod""/>
<parameter value=""{inputRequest.PreferredRate}"" key=""preferredRate""/>
</usecase>
</usecases>
</list>";
        }
        private static string AddOptionalTags(InputRequestModel inputRequestModel)
        {
            var stringBuilder = new StringBuilder();

            if (inputRequestModel.Guarantors != null && inputRequestModel.Guarantors.Any())
                stringBuilder.Append($@"<parameter value=""{string.Join("#", inputRequestModel.Guarantors.Select(x => x.GuarantorCustomerNumber).ToList())}"" key=""guarantorCustomerNumber""/>
                <parameter value=""{string.Join("#", inputRequestModel.Guarantors.Select(x => x.GuarantorPercentage).ToList())}"" key=""guarantorPercentage""/>");

            return stringBuilder.ToString();
        }
    }
}

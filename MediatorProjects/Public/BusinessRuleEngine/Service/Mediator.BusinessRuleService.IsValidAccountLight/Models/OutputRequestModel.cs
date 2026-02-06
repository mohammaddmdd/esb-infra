using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.BusinessRuleService.IsValidAccountLight.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string customerNumber)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-customer-account-light-list"">
                                    <parameter key=""customerId"" value=""{customerNumber}"" type=""constant""/>
                                    <parameter key=""simplifyMode"" value=""true"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

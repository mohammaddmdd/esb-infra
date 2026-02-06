using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetLifeInsuranceCompanyInfo.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name= ""get-all-life-insurance-company-info"">
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

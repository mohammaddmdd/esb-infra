using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.EconomicalSectionsIlcCreditService.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var branch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                <usecase name=""ilc-credit-economical-sections-service"">
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

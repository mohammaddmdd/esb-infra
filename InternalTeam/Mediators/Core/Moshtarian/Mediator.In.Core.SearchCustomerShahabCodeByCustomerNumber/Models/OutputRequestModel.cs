using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchCustomerShahabCodeByCustomerNumber.Models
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
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase pattern=""search-customer-shahab-code-by-customerNumber.txt"" subsystem=""customer""  name=""search-customer-shahab-code-by-customerNumber"">
                                    <request no=""1"">
                                        <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
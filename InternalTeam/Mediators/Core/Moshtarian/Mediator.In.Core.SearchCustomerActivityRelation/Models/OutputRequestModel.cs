using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchCustomerActivityRelation.Models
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
                                <usecase pattern=""search-customer-activity-relation.txt"" subsystem=""customer"" name=""search-customer-activity-relation"">
                                    <request no=""1"">
                                        <parameter key=""customerNumbers"" value=""{string.Join(",",inputRequestModel.CustomerNumbers)}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

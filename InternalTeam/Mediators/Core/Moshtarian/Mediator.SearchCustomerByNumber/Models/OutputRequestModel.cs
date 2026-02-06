using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.SearchCustomerByNumber.Models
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
                <list>
                  <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
                      <usecase pattern=""search-customer-by-number-for-service.txt"" subsystem=""customer"" name=""search-customer-by-number-for-service"">
                          <request no=""1"">
                              <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                          </request>
                      </usecase>
                  </usecases>
                </list>";

        }
    }
}
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                              <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                 <usecase pattern=""check-is-in-blacklist-by-customer-number.txt"" subsystem=""customer"" name=""check-is-in-blacklist-by-customer-number"">
                                    <request no=""1"">
                                        <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                        <parameter key=""nationalCode"" value=""{inputRequest.NationalCode}"" type=""constant""/>
                                        <parameter key=""isReal"" value=""{inputRequest.IsReal}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.IntlMig.CustomerDepositsAmount.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string depositNumber, string swiftCode)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" currentBranch=""{currentBranch}"" ip=""{ip}"" basedir=""/resources/service_patterns/v1"" addressmode=""relative"">
                                <usecase pattern=""view-deposit-amount.txt"" subsystem=""deposit"" name=""view-deposit-amount"">
                                    <request no=""1""/>
                                    <request no=""2""/>
                                    <request no=""3"">
                                        <parameter type=""constant"" value=""{depositNumber}"" key=""depositNumber""/>
                                        <parameter type=""query"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = '{swiftCode}' "" key=""currencies""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
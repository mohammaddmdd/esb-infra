using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetCustomerInfoByDeposit.Models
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
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-customer-info-by-deposit"">
                                    <parameter key=""depositNumberOrIban"" value=""{inputRequest.DepositNumberOrIban}"" type=""constant""/>
                                    <parameter key=""relationValidationDate"" value=""{inputRequest.RelationValidationDate}"" type=""constant""/>
                                    <parameter key=""skipSecondary"" value=""{inputRequest.SkipSecondary}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

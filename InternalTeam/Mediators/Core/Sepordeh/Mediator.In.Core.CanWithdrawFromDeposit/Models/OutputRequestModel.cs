using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CanWithdrawFromDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var customerNumbers = string.Join("#", inputRequestModel.CustomerNumbers);

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""can-withdraw-from-deposit"">
                                    <parameter key=""depositNumberOrIban"" value=""{inputRequestModel.DepositNumberOrIban}"" type=""constant""/>
                                    <parameter key=""customerNumber"" value=""{customerNumbers}"" type=""constant""/>
                                    <parameter key=""date"" value=""{inputRequestModel.Date}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

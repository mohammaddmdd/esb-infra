using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CanBeDeposited.Models
{
    internal class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string depositNumberOrIban)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""can-deposit-from-deposit-sima"">
                                        <parameter key=""depositibanornumber"" value=""{depositNumberOrIban}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";
        }
    }
}

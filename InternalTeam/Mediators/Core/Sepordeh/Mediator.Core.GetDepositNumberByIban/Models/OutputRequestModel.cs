using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.GetDepositNumberByIban.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string iban)
        {
            var userName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var branch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                        <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                            <usecase name=""get-deposit-number-by-iban"">
                                                <parameter key=""ibanNumber"" value=""{iban.ToUpper()}"" type=""constant""/>
                                            </usecase>
                                        </usecases>
                                    </list>";
        }
    }
}

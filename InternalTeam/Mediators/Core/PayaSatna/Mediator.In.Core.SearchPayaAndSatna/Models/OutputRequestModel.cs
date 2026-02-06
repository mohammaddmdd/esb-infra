using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchPayaAndSatna.Models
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
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""search-ach-satna-request-service"">
                                    <parameter key=""endToEndId"" value=""{inputRequestModel.EndToEndId}"" type=""constant""/>
                                    <parameter key=""dueDate"" value=""{inputRequestModel.DueDate}"" type=""constant""/>
                                    <parameter key=""transactionId"" value=""{inputRequestModel.TransactionId}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
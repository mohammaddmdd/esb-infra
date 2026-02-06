using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.SearchBlockAndUnblockLetter.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string depositNumber)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""search-block-and-unblock-letter"">
                                    <parameter key=""depositNumber"" value=""{depositNumber}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
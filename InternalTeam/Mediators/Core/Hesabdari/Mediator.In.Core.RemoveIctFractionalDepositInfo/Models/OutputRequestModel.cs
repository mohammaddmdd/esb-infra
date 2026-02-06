using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.RemoveIctFractionalDepositInfo.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@" <?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""remove-ict-fractional-deposit-info"">
                                    <parameter key=""srcDepositNumber"" value=""{inputRequestModel.SourceDepositNumber}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

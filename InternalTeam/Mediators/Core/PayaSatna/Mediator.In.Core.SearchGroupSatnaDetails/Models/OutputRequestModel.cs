using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchGroupSatnaDetails.Models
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
                                <usecase name=""search-async-group-c2c-service"">
                                    <parameter key=""requestFromDate"" value=""{inputRequestModel.FromTransactionDate}"" type=""constant""/>
                                    <parameter key=""requestToDate"" value=""{inputRequestModel.ToTransactionDate}"" type=""constant""/>
                                    <parameter key=""asyncTrackerId"" value=""{inputRequestModel.AsyncTrackerId}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

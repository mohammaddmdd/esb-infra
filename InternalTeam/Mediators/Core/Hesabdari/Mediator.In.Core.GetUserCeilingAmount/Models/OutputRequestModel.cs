using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetUserCeilingAmount.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name= ""get-user-ceiling-amount"">
                                        <parameter key=""personnelCode"" value=""{inputRequestModel.PersonnelCode}"" type=""constant""/>
                                        <parameter key=""branchCode"" value=""{inputRequestModel.BranchCode}"" type=""constant""/>
                                        <parameter key=""swiftCode"" value=""{inputRequestModel.SwiftCode}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";
        }
    }
}

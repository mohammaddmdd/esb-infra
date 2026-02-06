using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GroupPaymenAccountInfoInquiry.Models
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
                            <usecase name=""group-payment-account-info-inquiry"">
                                <parameter key=""sourceDeposit"" value=""{inputRequestModel.SourceDepNum}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""{inputRequestModel.IsoCode}"" type=""constant""/>
                                <parameter key=""branchCode"" value=""{inputRequestModel.BranchCode}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
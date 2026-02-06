using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.In.Core.PenaltyRemissionAfterSettleDate.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            string currentDate = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("CurrentDate"))
            {
                if (SystemSettings.RequestManagerOptions.GrantAccessAutomatically)
                {
                    currentDate = dispatcherMessage.RequestHeaders["CurrentDate"].FirstOrDefault();
                    currentDate = $@"currentDate=""{currentDate}""";
                }
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""penalty-remission-after-settle-date"" {currentDate}>
                                    <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}"" type=""constant""/>
                                    <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}"" type=""constant""/>
                                    <parameter key=""remissionAmount"" value=""{inputRequestModel.RemissionAmount}"" type=""constant""/>
                                    <parameter key=""approvalReference"" value=""{inputRequestModel.ApprovalReference}"" type=""constant""/>
                                    <parameter key=""sanctionNumber"" value=""{inputRequestModel.SanctionNumber}"" type=""constant""/>
                                    <parameter key=""description"" value=""{inputRequestModel.Description}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

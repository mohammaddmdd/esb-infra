using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;


namespace Mediator.In.Core.AddAutoReceiveInstallment.Models
{
    public class OutputRequestModel
    {
        public static string GenerateCoreXmlRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel, ILogger logger)
        {

            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                var accessToken = dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault();
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            if (!string.IsNullOrWhiteSpace(requestModel.CurrentBranch))
            {
                currentBranch = requestModel.CurrentBranch;
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""add-autoReceiveInstallment"">
                                    <parameter key=""fileNumber"" value=""{requestModel.FileNumber}""/>
                                    <parameter key=""depositNumber"" value=""{string.Join("#", requestModel.DepositNumbers)}""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

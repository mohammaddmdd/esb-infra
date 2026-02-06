using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.In.Core.RemainingPenaltyRemissionAmount.Models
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
        <usecase name=""remaining-penalty-remission-amount-for-service"" {currentDate}>
            <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
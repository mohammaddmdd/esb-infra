using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.In.Core.ManageLastCirculation.Models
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
                    currentDate = dispatcherMessage.RequestHeaders["CurrentDate"].First();
                    currentDate = $@"currentDate=""{currentDate}""";
                }
            }

            return $@"<list>
<usecases username=""{username}"" password=""{password}"" currentBranch=""{currentBranch}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/initialization"">
<usecase pattern=""pattern/get-last-ten-box-circulation-service.txt"" subsystem=""gl"" name=""get-last-ten-box-circulation-service"" {currentDate}>
<request no=""1"">
<parameter key=""branchCode"" value=""{inputRequestModel.BranchId}"" type=""constant""/>
<parameter key=""personnelCode"" value=""{inputRequestModel.PersonnelCode}"" type=""constant""/>
<parameter key=""dateFrom"" value=""{inputRequestModel.FromDate}"" type=""constant""/>
<parameter key=""swiftCode"" value=""{inputRequestModel.CurrencyId}"" type=""constant""/>
</request>
</usecase>
</usecases>
</list>";
        }
    }
}

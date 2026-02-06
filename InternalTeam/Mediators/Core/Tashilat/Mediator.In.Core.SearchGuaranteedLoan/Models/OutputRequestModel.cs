using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Core.SearchGuaranteedLoan.Models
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
	<usecases ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
		<usecase name=""search-guaranteed-loan-file"" pattern=""search-guaranteed-loan-file.txt"">
			<parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}""/>
            {GetPagination(inputRequestModel)}
		</usecase>
	</usecases>
</list>";
        }

        private static string GetPagination(InputRequestModel inputRequestModel)
        {
            StringBuilder result = new StringBuilder();
            if (inputRequestModel.FirstIndex != null)
            {
                result.AppendLine($@"<parameter key=""firstIndex"" value=""{inputRequestModel.FirstIndex}""/>");
            }
            if (inputRequestModel.MaxCount != null)
            {
                result.AppendLine($@"<parameter key=""maxCount"" value=""{inputRequestModel.MaxCount}""/>");
            }
            return result.ToString();
        }
    }
}

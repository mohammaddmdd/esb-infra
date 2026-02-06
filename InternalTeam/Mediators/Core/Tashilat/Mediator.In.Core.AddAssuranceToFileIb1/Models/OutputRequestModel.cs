using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddAssuranceToFileIb1.Models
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
		<usecase name=""add-assurance-to-file-ib-1"">
			{GetBranchGroup(inputRequestModel.BranchGroup)}
			<parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}"" type=""constant""/>
			<parameter key=""assuranceSerial"" value=""{inputRequestModel.AssuranceSerial}"" type=""query""/>
			<parameter key=""usedCost"" value=""{inputRequestModel.UsedCost}"" type=""constant""/>
            {GetLocation(inputRequestModel.Location)}
            {GetCreditCardNumber(inputRequestModel.CreditCardNumber)}
            {GetSharedUsedAmount(inputRequestModel.SharedUsedAmount)}
		</usecase>
	</usecases>
</list>";
        }

        private static string GetBranchGroup(string branchGroup)
        {
            if (string.IsNullOrWhiteSpace(branchGroup))
                return string.Empty;
            return $@"<parameter key=""branchGroup"" value=""{branchGroup}"" type=""constant""/>";
        }

        private static string GetLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return string.Empty;
            return $@"<parameter key=""location"" value=""{location}"" type=""constant""/>";
        }

        private static string GetCreditCardNumber(string creditCardNumber)
        {
            if (string.IsNullOrWhiteSpace(creditCardNumber))
                return string.Empty;
            return $@"<parameter key=""creditCardNumber"" value=""{creditCardNumber}"" type=""constant""/>";
        }

        private static string GetSharedUsedAmount(string sharedUsedAmount)
        {
            if (string.IsNullOrWhiteSpace(sharedUsedAmount))
                return string.Empty;
            return $@"<parameter key=""sharedUsedAmount"" value=""{sharedUsedAmount}"" type=""constant""/>";
        }
    }
}
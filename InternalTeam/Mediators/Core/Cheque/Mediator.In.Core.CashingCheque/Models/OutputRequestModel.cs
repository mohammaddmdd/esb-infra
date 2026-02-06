using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.In.Core.CashingCheque.Helpers;

namespace Mediator.In.Core.CashingCheque.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            CommonHelpers.CustomerJoins(inputRequestModel.HolderCustomer, out string nationalityIdentifierHolder, out string shahabCodeHolder, out string customerTypeHolder);
            CommonHelpers.CustomerJoins(inputRequestModel.CarrierCheque, out string nationalityIdentifierCarrier, out string shahabCodeCarrier, out string customerTypeCarrier);

            var signId = string.Empty;
            if (inputRequestModel.SignId != null && inputRequestModel.SignId.Any(x => !string.IsNullOrWhiteSpace(x)))
                signId = string.Join("#", inputRequestModel.SignId.Select(x => x));
            var dueDate = inputRequestModel.DueDate.Replace("/", "");

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""ach-cashing-cheques"" subsystem=""cheque"" pattern=""ach-cashing-cheques.txt"" >
            <parameter type=""constant"" key=""sayadSerialNumber"" value=""{inputRequestModel.SayadId}""/>
            <parameter type=""constant"" key=""holderIban"" value=""{inputRequestModel.HolderIban}""/>
            <parameter type=""constant"" key=""nationalityIdentifierHolder"" value=""{nationalityIdentifierHolder}""/>
            <parameter type=""constant"" key=""shahabCodeHolder"" value=""{shahabCodeHolder}""/>
            <parameter type=""constant"" key=""customerTypeHolder"" value=""{customerTypeHolder}""/>
            <parameter type=""constant"" key=""nationalityIdentifierCarrier"" value=""{nationalityIdentifierCarrier}""/>
            <parameter type=""constant"" key=""shahabCodeCarrier"" value=""{shahabCodeCarrier}""/>
            <parameter type=""constant"" key=""customerTypeCarrier"" value=""{customerTypeCarrier}""/>
            <parameter type=""constant"" key=""depositNumber"" value=""{inputRequestModel.DepositNumber}""/>
            <parameter type=""constant"" key=""signId"" value=""{signId}""/>
            <parameter type=""constant"" key=""cashingDueDate"" value=""{dueDate}""/>
            <parameter type=""constant"" key=""cashingAmount"" value=""{inputRequestModel.Amount}""/>
        </usecase>
    </usecases>
</list>";
        }


    }
}

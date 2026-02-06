using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.BlockAmountForSiagh.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, string TransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var iban = string.IsNullOrEmpty(inputRequest.Iban) ? inputRequest.DepositNumber : inputRequest.Iban;

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""block-deposit-amount"" transactionId=""{TransactionId}"">
            <parameter key=""iban"" value=""{iban}"" type=""constant""/>
            <parameter key=""organizationCode"" value=""{inputRequest.Organization}"" type=""constant""/>
            <parameter key=""swiftCode"" value=""{inputRequest.SwiftCode}"" type=""constant""/>
            <parameter key=""blockTypeCode"" value=""partialAmountBlockType"" type=""constant""/>
            <parameter key=""blockAmount"" value=""{inputRequest.BlockAmounts}"" type=""constant""/>
            <parameter key=""isInterestBlock"" value=""true"" type=""constant""/>
            <parameter key=""letterNumber"" value=""{inputRequest.LetterNumber}"" type=""constant""/>
            <parameter key=""letterTitle"" value=""{inputRequest.LetterTitle}"" type=""constant""/>
            <parameter key=""letterContext"" value=""{inputRequest.LetterContext}"" type=""constant""/>
            <parameter key=""letterCauseCode"" value=""{inputRequest.LetterCause}"" type=""constant""/>
            <parameter key=""letterDate"" value=""{inputRequest.LetterDate}"" type=""constant""/>
            <parameter key=""letterReceiptDate"" value=""{inputRequest.LetterReceiptDate}"" type=""constant""/>
            <parameter key=""letterDeadline"" value=""{inputRequest.DeadlineDate}"" type=""constant""/>
            <parameter key=""letterContextImage"" value=""{inputRequest.ContextImage}"" type=""constant""/>
            <parameter key=""letterPassword"" value=""{inputRequest.Password}"" type=""constant""/>
            <parameter key=""letterHasPassword"" value=""{inputRequest.Haspassword}"" type=""constant""/>
            <parameter key=""blockOrUnblockWithService"" value=""{inputRequest.BlockOrUnblockWithService ?? false}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

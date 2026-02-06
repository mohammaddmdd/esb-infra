using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.FullBlockDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, string TransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""full-block-deposit""  transactionId=""{TransactionId}"">
            <parameter key=""iban"" value=""{inputRequest.Iban}"" type=""constant""/>
            <parameter key=""organizationCode"" value=""{inputRequest.OrganizationCode}"" type=""constant""/>
            <parameter key=""swiftCode"" value=""{inputRequest.SwiftCode}"" type=""constant""/>
            <parameter key=""blockTypeCode"" value=""fullDepositBlockType"" type=""constant""/>
            <parameter key=""letterNumber"" value=""{inputRequest.LetterNumber}"" type=""constant""/>
            <parameter key=""letterTitle"" value=""{inputRequest.LetterTitle}"" type=""constant""/>
            <parameter key=""letterContext"" value=""{inputRequest.LetterContext}"" type=""constant""/>
            <parameter key=""letterCauseCode"" value=""{inputRequest.LetterCauseCode}"" type=""constant""/>
            <parameter key=""letterDate"" value=""{inputRequest.LetterDate}"" type=""constant""/>
            <parameter key=""letterReceiptDate"" value=""{inputRequest.LetterReceiptDate}"" type=""constant""/>
            <parameter key=""letterDeadline"" value=""{inputRequest.LetterDeadline}"" type=""constant""/>
            <parameter key=""letterContextImage"" value=""{inputRequest.LetterContextImage}"" type=""constant""/>
            <parameter key=""letterPassword"" value=""{inputRequest.LetterPassword}"" type=""constant""/>
            <parameter key=""letterHasPassword"" value=""{inputRequest.LetterHasPassword.ToString().ToLower()}"" type=""constant""/>
            <parameter key=""letterFileAddress"" value=""{inputRequest.LetterFileAddress}"" type=""constant""/>
            <parameter key=""sendSms"" value=""{inputRequest.SendSms}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

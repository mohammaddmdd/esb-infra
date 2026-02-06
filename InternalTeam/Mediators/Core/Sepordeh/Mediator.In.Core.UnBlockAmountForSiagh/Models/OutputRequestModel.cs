using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.UnBlockAmountForSiagh.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var iban = string.IsNullOrEmpty(inputRequestModel.Iban) ? inputRequestModel.DepositNumber : inputRequestModel.Iban;


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""cancel-block-deposit-amount"" transactionId=""{requestTransactionId}"">
                                <parameter key=""iban"" value=""{iban}"" type=""constant""/>
                                <parameter key=""organizationCode"" value=""{inputRequestModel.Organization}"" type=""constant""/>
                                <parameter key=""swiftCode"" value=""{inputRequestModel.SwiftCode}"" type=""constant""/>
                                <parameter key=""cancelBlockTypeCode"" value=""partialAmountCancelBlockType"" type=""constant""/>
                                <parameter key=""cancelBlockAmount"" value=""{inputRequestModel.CanceledBlockAmounts}"" type=""constant""/>
                                <parameter key=""isInterestCancelBlock"" value=""true"" type=""constant""/>                 
                                <parameter key=""relatedLetterNumber"" value=""{inputRequestModel.RelatedLetterNumber}"" type=""constant""/>
                                <parameter key=""letterNumber"" value=""{inputRequestModel.LetterNumber}"" type=""constant""/>
                                <parameter key=""letterTitle"" value=""{inputRequestModel.LetterTitle}"" type=""constant""/>
                                <parameter key=""letterContext"" value=""{inputRequestModel.LetterContext}"" type=""constant""/>
                                <parameter key=""letterCauseCode"" value=""{inputRequestModel.LetterCause}"" type=""constant""/>
                                <parameter key=""letterDate"" value=""{inputRequestModel.LetterDate}"" type=""constant""/>
                                <parameter key=""letterReceiptDate"" value=""{inputRequestModel.LetterReceiptDate}"" type=""constant""/>
                                <parameter key=""letterDeadline"" value=""{inputRequestModel.DeadlineDate}"" type=""constant""/>
                                <parameter key=""letterContextImage"" value=""{inputRequestModel.ContextImage}"" type=""constant""/>
                                <parameter key=""letterPassword"" value=""{inputRequestModel.Password}"" type=""constant""/>
                                <parameter key=""letterHasPassword"" value=""{inputRequestModel.Haspassword}"" type=""constant""/>
                                <parameter key=""blockOrUnblockWithService"" value=""{inputRequestModel.BlockOrUnblockWithService ?? false}"" type=""constant""/>
                            </usecase>
                        </usecases>
                        </list>";
        }
    }
}
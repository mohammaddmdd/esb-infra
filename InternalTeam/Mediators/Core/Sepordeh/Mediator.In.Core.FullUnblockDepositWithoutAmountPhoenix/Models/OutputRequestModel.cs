using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.FullUnblockDepositWithoutAmountPhoenix.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""full-unblock-deposit-without-amount-phoenix"" transactionId=""{requestTransactionId}"">
                                    <parameter key=""iban"" value=""{inputRequestModel.Iban}"" type=""constant""/>
                                    <parameter key=""swiftCode"" value=""{inputRequestModel.SwiftCode}"" type=""constant""/>
                                    <parameter key=""organizationCode"" value=""{inputRequestModel.OrganizationCode}"" type=""constant""/>
                                    <parameter key=""subSystem"" value=""ESB"" type=""constant""/>
                                    <parameter key=""letterPassword"" value=""{inputRequestModel.LetterPassword}"" type=""constant""/>
                                    <parameter key=""relatedLetterNumber"" value=""{inputRequestModel.RelatedLetterNumber}"" type=""constant""/>
                                    <parameter key=""letterNumber"" value=""{inputRequestModel.LetterNumber}"" type=""constant""/>
                                    <parameter key=""letterTitle"" value=""{inputRequestModel.LetterTitle}"" type=""constant""/>
                                    <parameter key=""letterContext"" value=""{inputRequestModel.LetterContext}"" type=""constant""/>
                                    <parameter key=""letterCauseCode"" value=""{inputRequestModel.LetterCauseCode}"" type=""constant""/>
                                    <parameter key=""letterDate"" value=""{inputRequestModel.LetterDate}"" type=""constant""/>
                                    <parameter key=""letterReceiptDate"" value=""{inputRequestModel.LetterReceiptDate}"" type=""constant""/>
                                    <parameter key=""letterDeadline"" value=""{inputRequestModel.LetterDeadline}"" type=""constant""/>
                                    <parameter key=""letterContextImage"" value=""{inputRequestModel.LetterContextImage}"" type=""constant""/>
                                    <parameter key=""withdrawTraceNumber"" value=""{inputRequestModel.WithdrawTraceNumber}"" type=""constant""/>
                                    <parameter key=""depositTraceNumber"" value=""{inputRequestModel.DepositTraceNumber}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
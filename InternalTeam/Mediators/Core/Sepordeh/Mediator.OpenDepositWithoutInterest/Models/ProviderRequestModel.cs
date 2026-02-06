
namespace Mediator.OpenDepositWithoutInterest.Models
{
         
    public class ProviderRequestModel
    {
        public static string Create(InputRequestModel requestItem, string username, string password, string branch, string ip)
        {

            return $@"<list>
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{(string.IsNullOrEmpty(requestItem.CurrentBranchCode) ? branch : requestItem.CurrentBranchCode) }"">
                    <usecase pattern=""open-simple-special-deposit.txt"" subsystem=""deposit"" name=""open-simple-special-deposit"">
                        <request no=""1""/>
                        <request no=""2"">
                        <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}"" type=""constant""/>
                        <parameter key=""depositType"" value=""{requestItem.DeposType}"" type=""constant""/>
                        <parameter key=""currency"" value=""select isoCode from SwiftInfo where swiftCode='{requestItem.Currency}'"" type=""query""/>
                        <parameter key=""sourceDeposit"" value=""{requestItem.SourceDeposit}"" type=""constant""/>
                        <parameter key=""amount"" value=""{requestItem.Amount}"" type=""constant""/>
                        <parameter key=""transactionId"" value=""{requestItem.TransactionId}"" type=""constant""/>
                        <parameter key=""relationValidationEndDate"" value=""{requestItem.RelationValidationEndDate }"" type=""constant""/>
                        <parameter key=""signValidationEndDate"" value=""{requestItem.SignValidationEndDate }"" type=""constant""/>
                        <parameter key=""relationValidationStartDate"" value=""{requestItem.RelationValidationStartDate }"" type=""constant""/>
                        <parameter key=""signValidationStartDate"" value=""{requestItem.SignValidationStartDate }"" type=""constant""/>
                        <parameter key=""causeTypeCode"" value=""{requestItem.CauseTypeCode}"" type=""constant""/>
                        <parameter key=""openerBranch"" value=""{requestItem.OpenerBranch}"" type=""constant""/>
                        </request>
                    </usecase>
                </usecases>
                </list>";
        }
    }
}

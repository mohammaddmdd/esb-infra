using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.Core.GetLoanList.Models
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
                                <usecase name=""search-loan"">
                                    <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
                                    <parameter key=""customerNumber"" value=""{(inputRequestModel.CustomerNumber != null ? inputRequestModel.CustomerNumber.ToString() : "")}""/>
                                    <parameter key=""loanTypeCode"" value=""{inputRequestModel.LoanTypeCode}""/>
                                    <parameter key=""statusCode"" value=""{inputRequestModel.StatusCode}""/>
                                    <parameter key=""statusId"" value=""{inputRequestModel.StatusId}""/>
                                    <parameter key=""fromDate"" value=""{inputRequestModel.FromDate}""/>
                                    <parameter key=""toDate"" value=""{inputRequestModel.ToDate}""/>
                                    <parameter key=""firstIndex"" value=""{(inputRequestModel.FirstIndex != null ? inputRequestModel.FirstIndex.ToString() : "")}""/>
                                    <parameter key=""maxCount"" value = ""{(inputRequestModel.MaxCount != null ? inputRequestModel.MaxCount.ToString() : "")}"" />                                  
                                    <parameter key=""userGroup"" value = ""{(inputRequestModel.UserGroup != null ? inputRequestModel.UserGroup.ToString() : "")}"" />
                                    <parameter key=""firstInstallmentIndex"" value = ""{(inputRequestModel.FirstInstallment != null ? inputRequestModel.FirstInstallment.ToString() : "")}"" />
                                    <parameter key=""maxInstallmentCount"" value = ""{(inputRequestModel.MaxInstallmentCount != null ? inputRequestModel.MaxInstallmentCount.ToString() : "")}"" />
                                    <parameter key=""effectiveDate"" value = ""{inputRequestModel.EffectiveDate}""/>
                                    <parameter key=""manualId"" value = ""{inputRequestModel.ManualId}""/>
                                    <parameter key=""unPayedInstallmentCount"" value = ""{inputRequestModel.UnPayedInstallmentCount}"" />
                                    {AddBranchGroupCode(inputRequestModel.BranchGroup)}
                                    </usecase>
                            </usecases>
                        </list>";
        }
        private static string AddBranchGroupCode(string branchGroup)
        {
            var optionalTags = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(branchGroup))
                optionalTags.Append($@"<parameter key=""branchGroupCode"" value=""{branchGroup}"" type=""constant""/>");

            return optionalTags.ToString();
        }
    }
}
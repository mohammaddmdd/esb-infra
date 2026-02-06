using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ApproveLoanFile.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""approve-loanFile"">
            <parameter key=""branchGroup"" value=""{inputRequestModel.BranchGroup}""/>
            <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}""/>
            <parameter key=""loanTypeCode"" value=""{inputRequestModel.LoanTypeCode}""/>
            <parameter key=""requestedAmount"" value=""{inputRequestModel.RequestedAmount}""/>
            <parameter key=""description"" value=""{inputRequestModel.Description}""/>
            <parameter key=""approvedInstallmentCount"" value=""{inputRequestModel.ApprovalInstallmentCount}""/>
            <parameter key=""approvedInstallmentPeriod"" value=""{inputRequestModel.ApprovalInstallmentPeriod}"" type=""constant""/>
            <parameter key=""economicalSectionCode"" value=""{inputRequestModel.EconomicalSectionCode}""/>
            <parameter key=""useType"" value=""{inputRequestModel.UseType}""/>
            <parameter key=""exceptionCode"" value=""{inputRequestModel.ExceptionCode}""/>
            <parameter key=""govCommitmentFromInterest"" value=""{inputRequestModel.GovCommitmentFromInterest}""/>
            <parameter key=""loanDenotation"" value=""{inputRequestModel.LoanDenotation}""/>
            <parameter key=""requestNoIndex"" value=""{inputRequestModel.RequestNoIndex}""/>
            <parameter key=""requestNoYear"" value=""{inputRequestModel.RequestNoYear}""/>
            <parameter key=""subEconomicalSectionCode"" value=""{inputRequestModel.SubEconomicalSectionCode}""/>
            <parameter key=""specialInterest"" value=""{inputRequestModel.SpecialInterest}""/>
            <parameter key=""practitionerCount"" value=""{inputRequestModel.PractitionerCount}""/>
            <parameter key=""inquiryNumber"" value=""{inputRequestModel.InquiryNumber}""/>
            <parameter key=""consumptionPlaceCode"" value=""{inputRequestModel.ConsumptionPlaceCode}""/>
            <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}


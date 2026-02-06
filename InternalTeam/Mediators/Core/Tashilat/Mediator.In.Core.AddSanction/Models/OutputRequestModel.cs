using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Core.AddSanction.Models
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
		<usecase name=""add-sanction"">
			<parameter type=""constant"" key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}""/>
			<parameter type=""constant"" key=""loanTypeCode"" value=""{inputRequestModel.LoanTypeCode}""/>
			<parameter type=""constant"" key=""requestedAmount"" value=""{inputRequestModel.RequestedAmount}""/>
			<parameter type=""constant"" key=""approvalRefrence"" value=""{inputRequestModel.ApprovalRefrence}""/>
			<parameter type=""constant"" key=""amount"" value=""{inputRequestModel.Amount}""/>
			<parameter type=""constant"" key=""breakPeriod"" value=""{inputRequestModel.BreakPeriod}""/>
			<parameter type=""constant"" key=""sanctionDuration"" value=""{inputRequestModel.SanctionDuration}""/>
			<parameter type=""constant"" key=""description"" value=""{inputRequestModel.Description}""/>
			<parameter type=""constant"" key=""duration"" value=""{inputRequestModel.Duration}""/>
			<parameter type=""constant"" key=""specialSanctionNumber"" value=""{inputRequestModel.SpecialSanctionNumber}""/>
			<parameter type=""constant"" key=""reasonTypeCode"" value=""{inputRequestModel.ReasonTypeCode}""/>
			<parameter type=""constant"" key=""approvedPrepayment"" value=""{inputRequestModel.ApprovedPrepayment}""/>
			<parameter type=""constant"" key=""assuranceTypeDescription"" value=""{inputRequestModel.AssuranceTypeDescription}""/>
			<parameter type=""constant"" key=""assuranceTypePercent"" value=""{inputRequestModel.AssuranceTypePercent}""/>
             {AddOptional(inputRequestModel)}
			 </usecase>
	</usecases>
</list>


";
        }

		public static string AddOptional(InputRequestModel inputRequestModel)
		{
            var optionalTags = new StringBuilder();
            if (!string.IsNullOrEmpty(inputRequestModel.BranchGroup))
                optionalTags.Append($@"<parameter type=""constant"" key=""branchGroup"" value=""{inputRequestModel.BranchGroup}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.ApprovedInstallmentCount))
                optionalTags.Append($@"<parameter type=""constant"" key=""approvedInstallmentCount"" value=""{inputRequestModel.ApprovedInstallmentCount}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.ApprovedInstallmentPeriod))
                optionalTags.Append($@"<parameter type=""constant"" key=""approvedInstallmentPeriod"" value=""{inputRequestModel.ApprovedInstallmentPeriod}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.MerchandisePrice))
                optionalTags.Append($@"<parameter type=""constant"" key=""merchandisePrice"" value=""{inputRequestModel.MerchandisePrice}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.FileNumber))
                optionalTags.Append($@"<parameter type=""constant"" key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.PreferedRate))
                optionalTags.Append($@"<parameter type=""constant"" key=""preferedRate"" value=""{inputRequestModel.PreferedRate}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.AssuranceTypeCode))
                optionalTags.Append($@"<parameter type=""constant"" key=""assuranceTypeCode"" value=""{inputRequestModel.AssuranceTypeCode}""/>");
            if (!string.IsNullOrEmpty(inputRequestModel.CashInterestAmount))
                optionalTags.Append($@"<parameter type=""constant"" key=""cashInterestAmount"" value=""{inputRequestModel.CashInterestAmount}""/>");
            return optionalTags.ToString();
        }
    }
}

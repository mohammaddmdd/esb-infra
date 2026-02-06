using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.AddPromissoryNoteAssurance.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var requestBoody = new StringBuilder();

            requestBoody.AppendLine($@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
	<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
		<usecase name=""add-promissory-note-assurance"">
			<parameter type=""constant"" key=""serviceType"" value=""promissoryByService""/>
			<parameter type=""constant"" key=""customerNo"" value=""{inputRequestModel.CustomerNumber}""/>
			<parameter type=""constant"" key=""assuranceTypeCode"" value=""{inputRequestModel.AssuranceTypeCode}""/>
			<parameter type=""constant"" key=""price"" value=""{inputRequestModel.Price}""/>
			<parameter type=""constant"" key=""mortgageDuration"" value=""{inputRequestModel.MortgageDuration}""/>
			<parameter type=""constant"" key=""mortgageStartDate"" value=""{inputRequestModel.MortgageStartDate}""/>
			<parameter type=""constant"" key=""promissoryNoteNumber"" value=""{string.Join("#", inputRequestModel.PromissoryNoteNumber)}""/>
			<parameter type=""constant"" key=""promissoryNoteAmount"" value=""{string.Join("#", inputRequestModel.PromissoryNoteAmount)}""/>");

            if (inputRequestModel.PromissoryNoteIssueDate != null && inputRequestModel.PromissoryNoteIssueDate.Any())
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""promissoryNoteIssueDate"" value=""{string.Join("#", inputRequestModel.PromissoryNoteIssueDate)}""/>");
            }
            else
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""promissoryNoteIssueDate"" value=""""/>");
            }

            if (inputRequestModel.PromissoryNoteExpireDate != null && inputRequestModel.PromissoryNoteExpireDate.Any())
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""promissoryNoteExpireDate"" value=""{string.Join("#", inputRequestModel.PromissoryNoteExpireDate)}""/>");
            }
            else
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""promissoryNoteExpireDate"" value=""""/>");
            }

            if (inputRequestModel.IsSpecial != null)
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""isSpecial"" value=""{inputRequestModel.IsSpecial.ToString().ToLower()}""/>");
            }
           
            if (!string.IsNullOrEmpty(inputRequestModel.UniqueTrackingCode))
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""uniqueTrackingCode"" value=""{inputRequestModel.UniqueTrackingCode}""/>");
            }
      
            if (!string.IsNullOrEmpty(inputRequestModel.RelatedFileNumber))
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""relatedFileNumber"" value=""{inputRequestModel.RelatedFileNumber}""/>");
            }

            if (inputRequestModel.AttCode != null && inputRequestModel.AttCode.Any() && !inputRequestModel.AttCode.Any(item => string.IsNullOrEmpty(item)))
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""attCode"" value=""{string.Join("#", inputRequestModel.AttCode)}""/>");
            }

            if (inputRequestModel.AttValue != null && inputRequestModel.AttValue.Any() && !inputRequestModel.AttValue.Any(item => string.IsNullOrEmpty(item)))
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""attValue"" value=""{string.Join("#", inputRequestModel.AttValue)}""/>");
            }

            if (inputRequestModel.AssuranceInfo != null && inputRequestModel.AssuranceInfo.Any())
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""promissoryNoteIndex"" value=""{string.Join("#", inputRequestModel.AssuranceInfo.Select(item => item.PromissoryNoteIndex).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""totalTreasuryNumber"" value=""{string.Join("#", inputRequestModel.AssuranceInfo.Select(item => item.TotalTreasuryNumber).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""totalTreasurySeries"" value=""{string.Join("#", inputRequestModel.AssuranceInfo.Select(item => item.TotalTreasurySeries).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""demandNote"" value=""{string.Join("#", inputRequestModel.AssuranceInfo.Select(item => item.DemandNote.ToString().ToLower()))}""/>");

                if (!inputRequestModel.AssuranceInfo.Any(item => string.IsNullOrEmpty(item.InsteadOfPaying)))
                {
                    requestBoody.AppendLine($@"<parameter type=""constant"" key=""insteadOfPaying"" value=""{string.Join("#", inputRequestModel.AssuranceInfo.Select(item => item.InsteadOfPaying).ToList())}""/>");
                }

                if (!inputRequestModel.AssuranceInfo.Any(item => string.IsNullOrEmpty(item.Remittance)))
                {
                    requestBoody.AppendLine($@"<parameter type=""constant"" key=""remittance"" value=""{string.Join("#", inputRequestModel.AssuranceInfo.Select(item => item.Remittance).ToList())}""/>");
                }
            }

            if (inputRequestModel.UnderwriterInfo != null)
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserIndex"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserIndex).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserCustomerNumber"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserCustomerNumber).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserCustomerName"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserCustomerName).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserFatherName"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserFatherName).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserJob"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserJob).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserNationalCode"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserNationalCode).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""endorserAddress"" value=""{string.Join("#", inputRequestModel.UnderwriterInfo.Select(item => item.EndorserAddress).ToList())}""/>");
            }

            if (inputRequestModel.SignersInfo != null)
            {
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryIndex"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryIndex).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryCustomerNumber"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryCustomerNumber).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryCustomerName"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryCustomerName).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryFatherName"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryFatherName).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryJob"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryJob).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryNationalCode"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryNationalCode).ToList())}""/>");
                requestBoody.AppendLine($@"<parameter type=""constant"" key=""signatoryAddress"" value=""{string.Join("#", inputRequestModel.SignersInfo.Select(item => item.SignatoryAddress).ToList())}""/>");
            }

            requestBoody.AppendLine(@"</usecase>
	</usecases>
</list>");
            return requestBoody.ToString();
        }
    }
}

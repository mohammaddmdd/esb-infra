using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Core.UpdateIlcCreditService.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var stringBuilder = new StringBuilder();
            stringBuilder.Append($@"<?xml version=""1.0"" encoding=""UTF-8""?><list version=""2""><usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}""><usecase name=""update-ilc-credit-service"">");

            if (!string.IsNullOrEmpty(inputRequest.DepositNumber))
                stringBuilder.Append($@"<parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}""/>");
            if (!string.IsNullOrEmpty(inputRequest.TraitId))
                stringBuilder.Append($@"<parameter key=""traitId"" value=""{inputRequest.TraitId}""/>");
            if (!string.IsNullOrEmpty(inputRequest.CreditNumber))
                stringBuilder.Append($@"<parameter key=""creditNumber"" value=""{inputRequest.CreditNumber}""/>");
            if (!string.IsNullOrEmpty(inputRequest.ConfirmInstructionsId))
                stringBuilder.Append($@"<parameter key=""confirmInstructionsId"" value=""{inputRequest.ConfirmInstructionsId}""/>");
            if (!string.IsNullOrEmpty(inputRequest.SupplierResourcesId))
                stringBuilder.Append($@"<parameter key=""supplierResourcesId"" value=""{inputRequest.SupplierResourcesId}""/>");
            if (!string.IsNullOrEmpty(inputRequest.ReceiverBranchCode))
                stringBuilder.Append($@"<parameter key=""receiverBranchCode"" value=""{inputRequest.ReceiverBranchCode}""/>");
            if (!string.IsNullOrEmpty(inputRequest.AdvisingAdvisorCode))
                stringBuilder.Append($@"<parameter key=""advisingAdvisorCode"" value=""{inputRequest.AdvisingAdvisorCode}""/>");
            if (!string.IsNullOrEmpty(inputRequest.OpenerAdvisorCode))
                stringBuilder.Append($@"<parameter key=""openerAdvisorCode"" value=""{inputRequest.OpenerAdvisorCode}""/>");
           if (!string.IsNullOrEmpty(inputRequest.DestinationCity))
                stringBuilder.Append($@"<parameter key=""destinationCity"" value=""{inputRequest.DestinationCity}""/>");
            if (!string.IsNullOrEmpty(inputRequest.StartingCity))
                stringBuilder.Append($@"<parameter key=""startingCity"" value=""{inputRequest.StartingCity}""/>");
            if (!string.IsNullOrEmpty(inputRequest.TotalDestinationPlace))
                stringBuilder.Append($@"<parameter key=""totalDestinationPlace"" value=""{inputRequest.TotalDestinationPlace}""/>");
            if (!string.IsNullOrEmpty(inputRequest.ProductReceivePlace))
                stringBuilder.Append($@"<parameter key=""productReceivePlace"" value=""{inputRequest.ProductReceivePlace}""/>");
            if (!string.IsNullOrEmpty(inputRequest.PerformaEndDate))
                stringBuilder.Append($@"<parameter key=""performaEndDate"" value=""{inputRequest.PerformaEndDate}""/>");
            if (!string.IsNullOrEmpty(inputRequest.PerformaStartDate))
                stringBuilder.Append($@"<parameter key=""performaStartDate"" value=""{inputRequest.PerformaStartDate}""/>");
            if (!string.IsNullOrEmpty(inputRequest.PerformaNumber))
                stringBuilder.Append($@"<parameter key=""performaNumber"" value=""{inputRequest.PerformaNumber}""/>");
            if (!string.IsNullOrEmpty(inputRequest.DepositNumberInEmployerBank))
                stringBuilder.Append($@"<parameter key=""depositNumberInEmployerBank"" value=""{inputRequest.DepositNumberInEmployerBank}""/>");
            if (!string.IsNullOrEmpty(inputRequest.LcProductWorth))
                stringBuilder.Append($@"<parameter key=""lcProductWorth"" value=""{inputRequest.LcProductWorth}""/>");
            if (!string.IsNullOrEmpty(inputRequest.InsuranceNumber))
                stringBuilder.Append($@"<parameter key=""insuranceNumber"" value=""{inputRequest.InsuranceNumber}""/>");
            if (!string.IsNullOrEmpty(inputRequest.EconomicalCode))
                stringBuilder.Append($@"<parameter key=""economicalCode"" value=""{inputRequest.EconomicalCode}""/>");
            if (!string.IsNullOrEmpty(inputRequest.InsuranceExpireDate))
                stringBuilder.Append($@"<parameter key=""InsuranceExpireDate"" value=""{inputRequest.InsuranceExpireDate}""/>");
            if (!string.IsNullOrEmpty(inputRequest.ISICCode))
                stringBuilder.Append($@"<parameter key=""ISICCode"" value=""{inputRequest.ISICCode}""/>");
            if (!string.IsNullOrEmpty(inputRequest.InterPaymentPercent))
                stringBuilder.Append($@"<parameter key=""interPaymentPercent"" value=""{inputRequest.InterPaymentPercent}""/>");
            if (!string.IsNullOrEmpty(inputRequest.PrePaymentPercent))
                stringBuilder.Append($@"<parameter key=""prePaymentPercent"" value=""{inputRequest.PrePaymentPercent}""/>");
            if (!string.IsNullOrEmpty(inputRequest.EndDate))
                stringBuilder.Append($@"<parameter key=""endDate"" value=""{inputRequest.EndDate}""/>");
            if (!string.IsNullOrEmpty(inputRequest.StartDate))
                stringBuilder.Append($@"<parameter key=""startDate"" value=""{inputRequest.StartDate}""/>");
            if (!string.IsNullOrEmpty(inputRequest.AvailableWithId))
                stringBuilder.Append($@"<parameter key=""availableWithId"" value=""{inputRequest.AvailableWithId}""/>");
            if (!string.IsNullOrEmpty(inputRequest.TransportDays))
                stringBuilder.Append($@"<parameter key=""transportDays"" value=""{inputRequest.TransportDays}""/>");
            if (!string.IsNullOrEmpty(inputRequest.UcVersion))
                stringBuilder.Append($@"<parameter key=""ucVersion"" value=""{inputRequest.UcVersion}""/>");
            if (!string.IsNullOrEmpty(inputRequest.BeneficiaryType))
                stringBuilder.Append($@"<parameter key=""beneficiaryType"" value=""{inputRequest.BeneficiaryType}""/>");
            if (!string.IsNullOrEmpty(inputRequest.BeneficiaryName))
                stringBuilder.Append($@"<parameter key=""beneficiaryName"" value=""{inputRequest.BeneficiaryName}""/>");
            if (!string.IsNullOrEmpty(inputRequest.BeneficiaryLastName))
                stringBuilder.Append($@"<parameter key=""beneficiaryLastName"" value=""{inputRequest.BeneficiaryLastName}""/>");
            if (!string.IsNullOrEmpty(inputRequest.NationalCode))
                stringBuilder.Append($@"<parameter key=""nationalCode"" value=""{inputRequest.NationalCode}""/>");
            if (!string.IsNullOrEmpty(inputRequest.IbanNumber))
                stringBuilder.Append($@"<parameter key=""ibanNumber"" value=""{inputRequest.IbanNumber}""/>");
            if (!string.IsNullOrEmpty(inputRequest.BeneficiaryAddress))
                stringBuilder.Append($@"<parameter key=""beneficiaryAddress"" value=""{inputRequest.BeneficiaryAddress}""/>");
            if (!string.IsNullOrEmpty(inputRequest.ProducerInfo))
                stringBuilder.Append($@"<parameter key=""producerInfo"" value=""{inputRequest.ProducerInfo}""/>");
            if (!string.IsNullOrEmpty(inputRequest.Comment))
                stringBuilder.Append($@"<parameter key=""comment"" value=""{inputRequest.Comment}""/>");
            if (!string.IsNullOrEmpty(inputRequest.DurablePaymentDetails))
                stringBuilder.Append($@"<parameter key=""durablePaymentDetails"" value=""{inputRequest.DurablePaymentDetails}""/>");
            if (!string.IsNullOrEmpty(inputRequest.CostsDetail))
                stringBuilder.Append($@"<parameter key=""costsDetail"" value=""{inputRequest.CostsDetail}""/>");
            if (!string.IsNullOrEmpty(inputRequest.ProductDescription))
                stringBuilder.Append($@"<parameter key=""productDescription"" value=""{inputRequest.ProductDescription}""/>");
            if (!string.IsNullOrEmpty(inputRequest.GuaranteePercent))
                stringBuilder.Append($@"<parameter key=""guaranteePercent"" value=""{inputRequest.GuaranteePercent}""/>");
            if (!string.IsNullOrEmpty(inputRequest.GuarantorCustomerNumber))
                stringBuilder.Append($@"<parameter key=""guarantorCustomerNumber"" value=""{inputRequest.GuarantorCustomerNumber}""/>");

            stringBuilder.Append($@"</usecase></usecases></list>");
            return stringBuilder.ToString();
         }
    }
}
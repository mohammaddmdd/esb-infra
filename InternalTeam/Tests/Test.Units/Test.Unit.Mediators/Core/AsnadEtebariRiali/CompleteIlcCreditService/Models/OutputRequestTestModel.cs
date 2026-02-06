using System.Text;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Helpers;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models
{
    public class OutputRequestTest
    {
        public static string Create(InputRequestTest inputRequest, string username, string password, string ip, string currentBranch)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.Append($@"<?xml version=""1.0"" encoding=""UTF-8""?><list version=""2""><usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}""><usecase name=""complete-ilc-credit-service"">");

            stringBuilder.Append($@"<parameter key=""creditNumber"" value=""{inputRequest.CreditNumber}""/>");

            CommonHelper.AddOnNotNull(stringBuilder, "confirmInstructionsId", inputRequest.ConfirmInstructionsId);
            CommonHelper.AddOnNotNull(stringBuilder, "supplierResourcesId", inputRequest.SupplierResourcesId);
            CommonHelper.AddOnNotNull(stringBuilder, "receiverBranchCode", inputRequest.ReceiverBranchCode);
            CommonHelper.AddOnNotNull(stringBuilder, "advisingAdvisorCode", inputRequest.AdvisingAdvisorCode);
            CommonHelper.AddOnNotNull(stringBuilder, "openerAdvisorCode", inputRequest.OpenerAdvisorCode);
            CommonHelper.AddOnNotNull(stringBuilder, "destinationCity", inputRequest.DestinationCity);
            CommonHelper.AddOnNotNull(stringBuilder, "startingCity", inputRequest.StartingCity);
            CommonHelper.AddOnNotNull(stringBuilder, "totalDestinationPlace", inputRequest.TotalDestinationPlace);
            CommonHelper.AddOnNotNull(stringBuilder, "productReceivePlace", inputRequest.ProductReceivePlace);
            CommonHelper.AddOnNotNull(stringBuilder, "performaEndDate", inputRequest.PerformaEndDate);
            CommonHelper.AddOnNotNull(stringBuilder, "performaStartDate", inputRequest.PerformaStartDate);
            CommonHelper.AddOnNotNull(stringBuilder, "performaNumber", inputRequest.PerformaNumber);
            CommonHelper.AddOnNotNull(stringBuilder, "depositNumberInEmployerBank", inputRequest.DepositNumberInEmployerBank);
            CommonHelper.AddOnNotNull(stringBuilder, "lcProductWorth", inputRequest.LcProductWorth);
            CommonHelper.AddOnNotNull(stringBuilder, "InsuranceExpireDate", inputRequest.InsuranceExpireDate);
            CommonHelper.AddOnNotNull(stringBuilder, "insuranceNumber", inputRequest.InsuranceNumber);
            CommonHelper.AddOnNotNull(stringBuilder, "economicalCode", inputRequest.EconomicalCode);
            CommonHelper.AddOnNotNull(stringBuilder, "ISICCode", inputRequest.ISICCode);
            CommonHelper.AddOnNotNull(stringBuilder, "interPaymentPercent", inputRequest.InterPaymentPercent);
            CommonHelper.AddOnNotNull(stringBuilder, "prePaymentPercent", inputRequest.PrePaymentPercent);
            CommonHelper.AddOnNotNull(stringBuilder, "endDate", inputRequest.EndDate);
            CommonHelper.AddOnNotNull(stringBuilder, "startDate", inputRequest.StartDate);
            CommonHelper.AddOnNotNull(stringBuilder, "depositNumber", inputRequest.DepositNumber);
            CommonHelper.AddOnNotNull(stringBuilder, "availableWithId", inputRequest.AvailableWithId);
            CommonHelper.AddOnNotNull(stringBuilder, "transportDays", inputRequest.TransportDays);
            CommonHelper.AddOnNotNull(stringBuilder, "ucVersion", inputRequest.UcVersion);
            CommonHelper.AddOnNotNull(stringBuilder, "beneficiaryType", inputRequest.BeneficiaryType);
            CommonHelper.AddOnNotNull(stringBuilder, "beneficiaryName", inputRequest.BeneficiaryName);
            CommonHelper.AddOnNotNull(stringBuilder, "beneficiaryLastName", inputRequest.BeneficiaryLastName);
            CommonHelper.AddOnNotNull(stringBuilder, "nationalCode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNull(stringBuilder, "ibanNumber", inputRequest.Iban);
            CommonHelper.AddOnNotNull(stringBuilder, "beneficiaryAddress", inputRequest.BeneficiaryAddress);
            CommonHelper.AddOnNotNull(stringBuilder, "producerInfo", inputRequest.ProducerInfo);
            CommonHelper.AddOnNotNull(stringBuilder, "comment", inputRequest.Comment);
            CommonHelper.AddOnNotNull(stringBuilder, "durablePaymentDetails", inputRequest.DurablePaymentDetails);
            CommonHelper.AddOnNotNull(stringBuilder, "costsDetail", inputRequest.CostsDetail);
            CommonHelper.AddOnNotNull(stringBuilder, "productDescription", inputRequest.ProductDescription);
            CommonHelper.AddOnNotNull(stringBuilder, "guaranteePercent", inputRequest.GuaranteePercent);
            CommonHelper.AddOnNotNull(stringBuilder, "guarantorCustomerNumber", inputRequest.GuarantorCustomerNumber);
            CommonHelper.AddOnNotNull(stringBuilder, "traitId", inputRequest.TraitId);

            stringBuilder.Append($@"</usecase></usecases></list>");
            return stringBuilder.ToString();
        }
    }
}
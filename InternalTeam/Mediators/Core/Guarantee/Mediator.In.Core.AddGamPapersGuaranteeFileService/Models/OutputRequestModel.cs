using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddGamPapersGuaranteeFileService.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

			string customerNumbers = null;

			if (inputRequestModel.CustomerNumbers.AnyNotNull())
			{
                customerNumbers = string.Join("#", inputRequestModel.CustomerNumbers);
			}

            string guarantorPercentage = null;

            if (inputRequestModel.GuarantorPercentage.AnyNotNull())
            {
                guarantorPercentage = string.Join("#", inputRequestModel.GuarantorPercentage);
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
<list version=""2"">
	<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
	    <usecase name=""add-gam-papers-guarantee-file-service"">
			<parameter key=""requestIdentifier"" value=""{inputRequestModel.RequestIdentifier}""/>
			<parameter key=""mainCustomerNumber"" value=""{inputRequestModel.MainCustomerNumber}""/>
			<parameter key=""customerNumbers"" value=""{customerNumbers}""/>
			<parameter key=""guarantorCustomerNumber"" value=""{inputRequestModel.GuarantorCustomerNumber}""/>
			<parameter key=""guarantorPercentage"" value=""{guarantorPercentage}""/>
			<parameter key=""guaranteeTypeCode"" value=""{inputRequestModel.GuaranteeTypeCode}""/>
			<parameter key=""cost"" value=""{inputRequestModel.Cost}""/>
			<parameter key=""duration"" value=""{inputRequestModel.Duration}""/>
			<parameter key=""cashDepositCurrencySwiftCode"" value=""{inputRequestModel.CashDepositCurrencySwiftCode}""/>
			<parameter key=""cashPercentage"" value=""{inputRequestModel.CashPercentage}""/>
			<parameter key=""economicalSectionId"" value=""{inputRequestModel.EconomicalSectionId}""/>
			<parameter key=""currencySwiftCode"" value=""{inputRequestModel.CurrencySwiftCode}""/>
			<parameter key=""practitionerTypeCode"" value=""{inputRequestModel.PractitionerTypeCode}""/>
			<parameter key=""centralBankRequestNumber"" value=""{inputRequestModel.CentralBankRequestNumber}""/>
			<parameter key=""stakeholderPractitionerTypeCode"" value=""{inputRequestModel.StakeholderPractitionerTypeCode}""/>
			<parameter key=""stakeholderCustomerNumber"" value=""{inputRequestModel.StakeholderCustomerNumber}""/>
			<parameter key=""mainCustomerDepositNumber"" value=""{inputRequestModel.MainCustomerDepositNumber}""/>
			<parameter key=""regulationsGoverning"" value=""{inputRequestModel.RegulationsGoverning}""/>
			<parameter key=""regulationsGoverningDetail"" value=""{inputRequestModel.RegulationsGoverningDetail}""/>
			<parameter key=""demandCondition"" value=""{inputRequestModel.DemandCondition}""/>
			<parameter key=""contractDate"" value=""{inputRequestModel.ContractDate}""/>
			<parameter key=""contractNumber"" value=""{inputRequestModel.ContractNumber}""/>
			<parameter key=""contractDetails"" value=""{inputRequestModel.ContractDetails}""/>
			<parameter key=""mutualPerson"" value=""{inputRequestModel.MutualPerson}""/>
			<parameter key=""purchaseInvoiceDate"" value=""{inputRequestModel.PurchaseInvoiceDate}""/>
			<parameter key=""purchaseInvoiceNumber"" value=""{inputRequestModel.PurchaseInvoiceNumber}""/>
			<parameter key=""purchaseInvoiceTopic"" value=""{inputRequestModel.PurchaseInvoiceTopic}""/>
			<parameter key=""purchaseInvoiceDescription"" value=""{inputRequestModel.PurchaseInvoiceDescription}""/>
			<parameter key=""requester"" value=""{inputRequestModel.Requester}""/>
			<parameter key=""stakeholderName"" value=""{inputRequestModel.StakeholderName}""/>
			<parameter key=""stakeholderLastName"" value=""{inputRequestModel.StakeholderLastName}""/>
			<parameter key=""stakeholderNationalCode"" value=""{inputRequestModel.StakeholderNationalCode}""/>
			<parameter key=""stakeholderCertificationNumber"" value=""{inputRequestModel.StakeholderCertificationNumber}""/>
			<parameter key=""stakeholderAddress"" value=""{inputRequestModel.StakeholderAddress}""/>
			<parameter key=""stakeholderPostalCode"" value=""{inputRequestModel.StakeholderPostalCode}""/>
			<parameter key=""stakeholderPhoneNumber"" value=""{inputRequestModel.StakeholderPhoneNumber}""/>
			<parameter key=""stakeholderIsStateOwned"" value=""{inputRequestModel.StakeholderIsStateOwned?.ToString().ToLower()}""/>
			<parameter key=""stakeholderIsReal"" value=""{inputRequestModel.StakeholderIsReal.ToString().ToLower()}""/>
			<parameter key=""stakeholderIsForeign"" value=""{inputRequestModel.StakeholderIsForeign.ToString().ToLower()}""/>
			<parameter key=""bankAccountNumber"" value=""{inputRequestModel.BankAccountNumber}""/>
			<parameter key=""thirdPartIsReal"" value=""{inputRequestModel.ThirdPartIsReal.ToString().ToLower()}""/>
			<parameter key=""thirdPartName"" value=""{inputRequestModel.ThirdPartName}""/>
			<parameter key=""thirdPartLastName"" value=""{inputRequestModel.ThirdPartLastName}""/>
			<parameter key=""thirdPartNationalCode"" value=""{inputRequestModel.ThirdPartNationalCode}""/>
			<parameter key=""grantConditionTitle"" value=""{inputRequestModel.GrantConditionTitle}""/>
		</usecase>
	</usecases>
</list>";
        }
    }
}

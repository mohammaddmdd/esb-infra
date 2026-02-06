using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AddGuaranteeFileService.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            var outPut = $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
					<list version=""2"">
						<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
							<usecase name=""add-guarantee-file-service"">
								<parameter key=""mainCustomerNumber"" value=""{inputRequest.MainCustomerNumber}""/>
								<parameter key=""guaranteeTypeCode"" value=""{inputRequest.GuaranteeTypeCode}""/>
								<parameter key=""cost"" value=""{inputRequest.Amount}""/>
								<parameter key=""duration"" value=""{inputRequest.Duration}""/>
								<parameter key=""cashDepositCurrencySwiftCode"" value=""{inputRequest.CashDepositCurrencySwiftCode}""/>
								<parameter key=""cashPercentage"" value=""{inputRequest.CashPercentage}""/>
								<parameter key=""economicalSectionId"" value=""{inputRequest.EconomicalSectionId}""/>
								<parameter key=""currencySwiftCode"" value=""{inputRequest.CurrencySwiftCode}""/>
								<parameter key=""practitionerTypeCode"" value=""{inputRequest.PractitionerTypeCode}""/>
								<parameter key=""stakeholderPractitionerTypeCode"" value=""{inputRequest.StakeholderPractitionerTypeCode}""/>
								<parameter key=""stakeholderIsReal"" value=""{inputRequest.StakeholderIsReal.ToSafeString()}""/>
								<parameter key=""stakeholderName"" value=""{inputRequest.StakeholderName}""/>
								<parameter key=""stakeholderLastName"" value=""{inputRequest.StakeholderLastName}""/>
								<parameter key=""stakeholderNationalCode"" value=""{inputRequest.StakeholderNationalCode}""/>
								<parameter key=""stakeholderCertificationNumber"" value=""{inputRequest.StakeholderCertificationNumber}""/>
								<parameter key=""stakeholderAddress"" value=""{inputRequest.StakeholderAddress}""/>
								<parameter key=""stakeholderPostalCode"" value=""{inputRequest.StakeholderPostalCode}""/>
								<parameter key=""stakeholderPhoneNumber"" value=""{inputRequest.StakeholderPhoneNumber}""/>
								<parameter key=""stakeholderIsForeign"" value=""{inputRequest.StakeholderIsForeign.ToSafeString()}""/>
								<parameter key=""stakeholderIsStateOwned"" value=""{inputRequest.StakeholderIsStateOwned.ToSafeString()}""/>
								<parameter key=""mainCustomerDepositNumber"" value=""{inputRequest.MainCustomerDepositNumber}""/>
								<parameter key=""regulationsGoverning"" value=""{inputRequest.RegulationsGoverning}""/>
								<parameter key=""regulationsGoverningDetail"" value=""{inputRequest.RegulationsGoverningDetail}""/>
								<parameter key=""demandCondition"" value=""{inputRequest.DemandCondition}""/>
								<parameter key=""contractDate"" value=""{inputRequest.ContractDate}""/>
								<parameter key=""contractNumber"" value=""{inputRequest.ContractNumber}""/>
								<parameter key=""contractDetails"" value=""{inputRequest.ContractDetails}""/>
								<parameter key=""mutualPerson"" value=""{inputRequest.MutualPerson}""/>
								<parameter key=""customBranchSwiftCode"" value=""{inputRequest.CustomBranchSwiftCode}""/>
								<parameter key=""customBankAssistantName"" value=""{inputRequest.CustomBankAssistantName}""/>
								<parameter key=""customId"" value=""{inputRequest.CustomId}""/>
								<parameter key=""customIssueNumber"" value=""{inputRequest.CustomIssueNumber}""/>
								<parameter key=""customGuaranteeNumber"" value=""{inputRequest.CustomGuaranteeNumber}""/>
								<parameter key=""customDepositNumber"" value=""{inputRequest.CustomDepositNumber}""/>
								<parameter key=""customPaymentType"" value=""{inputRequest.CustomPaymentType}""/>
								<parameter key=""customPaymentCode"" value=""{inputRequest.CustomPaymentCode}""/>
								<parameter key=""customIBAN"" value=""{inputRequest.CustomIBAN}""/>
								<parameter key=""stakeholderCustomerNumber"" value=""{inputRequest.StakeholderCustomerNumber}""/>
								{GenerateGrantors(inputRequest.GuarantorCustomerNumbers)}
								<parameter key=""thirdPartIsReal"" value=""{inputRequest.ThirdPartIsReal.ToSafeString()}""/>
								<parameter key=""thirdPartName"" value=""{inputRequest.ThirdPartName}""/>
								<parameter key=""thirdPartNationalCode"" value=""{inputRequest.ThirdPartNationalCode}""/>
								<parameter key=""thirdPartLastName"" value=""{inputRequest.ThirdPartLastName}""/>
								<parameter key=""grantConditionTitle"" value=""{inputRequest.GrantConditionTitle}""/>
							   {GenerateCustomerNumbers(inputRequest.CustomerNumbers)}
								<parameter key=""branchRequestSwiftCode"" value=""{inputRequest.BranchRequestSwiftCode}""/>
								<parameter key=""requester"" value=""{inputRequest.Requester}""/>
							</usecase>
						</usecases>
					</list>";
            return outPut;
        }

        private static string GenerateCustomerNumbers(List<string> customers)
        {
            if (customers == null || !customers.Any())
                return string.Empty;

            var result = string.Join("#", customers);
            result = $@"<parameter key=""customerNumbers"" value=""{result}""/>";
            return result;
        }
		private static string GenerateGrantors(List<string> grantors)
        {

			if (grantors == null || !grantors.Any())
				return string.Empty;
			var result = string.Join("#", grantors);
			result = $@"<parameter key=""guarantorCustomerNumber"" value=""{result}""/>";
			return result;
		}
    }
}
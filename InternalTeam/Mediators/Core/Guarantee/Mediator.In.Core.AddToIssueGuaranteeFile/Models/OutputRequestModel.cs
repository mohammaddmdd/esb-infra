using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.AddToIssueGuaranteeFile.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list version=""2"">
                <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                <usecase name=""add-to-issue-guarantee-file-service"">
                <parameter value=""{inputRequestModel.DemandIdentifier}"" key=""demandIdentifier""/>
                <parameter value=""{inputRequestModel.CustomId}"" key=""customId""/>
                <parameter value=""{inputRequestModel.Step}"" key=""step""/>
                <parameter value=""{inputRequestModel.BranchSwiftCode}""  key=""branchSwiftCode""/>
                <parameter value=""{inputRequestModel.MainCustomerNumber}"" key=""mainCustomerNumber""/>
                <parameter value=""{inputRequestModel.GuaranteeTypeCode}"" key=""guaranteeTypeCode""/>
                <parameter value=""{inputRequestModel.Cost}"" key=""cost""/>
                <parameter value=""{inputRequestModel.Duration}"" key=""duration""/>
                <parameter value=""{inputRequestModel.CashDepositCurrencySwiftCode}"" key=""cashDepositCurrencySwiftCode""/>
                <parameter value=""{inputRequestModel.CashPercentage}"" key=""cashPercentage""/>
                <parameter value=""{inputRequestModel.EconomicalSectionId}"" key=""economicalSectionId""/>
                <parameter value=""{inputRequestModel.EconomicalSectionISICCode}"" key=""economicalSectionISICCode""/>
                <parameter value=""{inputRequestModel.CurrencySwiftCode}"" key=""currencySwiftCode""/>
                <parameter value=""{inputRequestModel.PractitionerTypeCode}"" key=""practitionerTypeCode""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderPractitionerTypeCode}"" key=""stakeholderPractitionerTypeCode""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderIsReal}"" key=""stakeholderIsReal""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderName}"" key=""stakeholderName""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderLastName}"" key=""stakeholderLastName""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderAddress}"" key=""stakeholderAddress""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderIsForeign}"" key=""stakeholderIsForeign""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderNationalCode}"" key=""stakeholderNationalCode""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderCertificationNumber}"" key=""stakeholderCertificationNumber"" />
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderPostalCode}"" key=""stakeholderPostalCode""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderPhoneNumber}"" key=""stakeholderPhoneNumber""/>
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderCustomerNumber}"" key=""stakeholderCustomerNumber"" />
                <parameter value=""{inputRequestModel.StakeholderInfo.StakeholderIsStateOwned}""  key=""stakeholderIsStateOwned"" />
                <parameter value=""{inputRequestModel.MainCustomerDepositNumber}"" key=""mainCustomerDepositNumber""/>
                <parameter value=""{inputRequestModel.RegulationsGoverning}"" key=""regulationsGoverning""/>
                <parameter value=""{inputRequestModel.RegulationsGoverningDetail}"" key=""regulationsGoverningDetail""/>
                <parameter value=""{inputRequestModel.DemandCondition}"" key=""demandCondition""/>
                <parameter value=""{inputRequestModel.ContractDate}"" key=""contractDate""/>
                <parameter value=""{inputRequestModel.ContractNumber}"" key=""contractNumber""/>
                <parameter value=""{inputRequestModel.ContractDetails}"" key=""contractDetails""/>
                <parameter value=""{inputRequestModel.SanctionDuration}"" key=""sanctionDuration""/>
                <parameter value=""{inputRequestModel.SanctionDescription}"" key=""sanctionDescription""/>
                <parameter value=""{inputRequestModel.SanctionApprovalReference}"" key=""sanctionApprovalReference""/>
                {AddOptionalTags(inputRequestModel)}
                <parameter key=""mutualPerson"" value=""{inputRequestModel.MutualPerson}""/>
                <parameter key=""grantConditionTitle"" value=""{inputRequestModel.GrantConditionTitle}""/>
                <parameter key=""personnelCode"" value=""{inputRequestModel.PersonnelCode}""/>
                <parameter key=""commissionAmount"" value=""{inputRequestModel.CommissionAmount}""/> 
                <parameter key=""gracePeriod"" value=""{inputRequestModel.GracePeriod}""/>
                <parameter key=""preferredRate"" value=""{inputRequestModel.PreferredRate}""/>
                <parameter key=""passengers"" value=""{inputRequestModel.Passengers}""/>
                <parameter key=""requester"" value=""{inputRequestModel.Requester}""/>
                </usecase>
                </usecases>
                </list>";
        }

        private static string AddOptionalTags(InputRequestModel inputRequestModel)
        {
            var stringBuilder = new StringBuilder();
            
            if (inputRequestModel.Assurances != null && inputRequestModel.Assurances.Any())
                stringBuilder.Append($@"<parameter value=""{string.Join("#", inputRequestModel.Assurances.Select(x => x.AssuranceSerial).ToList())}"" key=""assuranceSerial""/>
                <parameter key=""assurancePercent"" value=""{string.Join("#", inputRequestModel.Assurances.Select(x => x.AssurancePercent).ToList())}"" />
                <parameter value=""{string.Join("#", inputRequestModel.Assurances.Select(x => x.AssuranceCommissionPercent).ToList())}"" key=""assuranceCommissionPercent""/>
                <parameter value=""{string.Join("#", inputRequestModel.Assurances.Select(x => x.AssuranceCommissionPreferredRate).ToList())}"" key=""assuranceCommissionPreferredRate""/>
                <parameter value=""{string.Join("#", inputRequestModel.Assurances.Select(x => x.NeededAssuranceAmount).ToList())}"" key=""neededAssuranceAmount""/>
                <parameter value=""{string.Join("#", inputRequestModel.Assurances.Select(x => x.AssuranceDescription).ToList())}"" key=""assuranceDescription""/>");
           
            if (inputRequestModel.Guarantors != null && inputRequestModel.Guarantors.Any())
                stringBuilder.Append($@"<parameter key=""guarantorCustomerNumber"" value=""{string.Join("#", inputRequestModel.Guarantors.Select(x => x.GuarantorCustomerNumber).ToList())}""/>
                <parameter key=""guarantorPercentage"" value=""{string.Join("#", inputRequestModel.Guarantors.Select(x => x.GuarantorPercentage).ToList())}""/>");

            if (inputRequestModel.SignerRelationTypeId != null && inputRequestModel.SignerRelationTypeId.Any())
                stringBuilder.Append($@"<parameter key=""signerRelationTypeId"" value=""{string.Join("#", inputRequestModel.SignerRelationTypeId.Select(x => x).ToList())}""/>");

            if (inputRequestModel.SignerCustomerNumber != null && inputRequestModel.SignerCustomerNumber.Any())
                stringBuilder.Append($@"<parameter key=""signerCustomerNumber"" value=""{string.Join("#", inputRequestModel.SignerCustomerNumber.Select(x => x).ToList())}""/>");

            if(!string.IsNullOrEmpty(inputRequestModel.MainCustomerDepositIban))
                stringBuilder.Append($@"<parameter key=""mainCustomerDepositIban"" value=""{inputRequestModel.MainCustomerDepositIban}""/>");

                stringBuilder.Append($@"<parameter key=""mainCustomerDepositIsDigital"" value=""{inputRequestModel.MainCustomerDepositIsDigital}""/>");
             
                stringBuilder.Append($@"<parameter key=""usePreviousData"" value=""{inputRequestModel.UsePreviousData}""/>");

            if (inputRequestModel.WithdrawDepositCustomerNumbers != null && inputRequestModel.WithdrawDepositCustomerNumbers.Any())
                stringBuilder.Append($@"<parameter key=""withdrawDepositCustomerNumbers"" value=""{string.Join(",", inputRequestModel.WithdrawDepositCustomerNumbers.Select(x => x).ToList())}""/>");

            return stringBuilder.ToString();
        }
    }
}

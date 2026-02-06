using Mediator.Core.CreateToGrantLoan.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Core.CreateToGrantLoan.Models
{
    internal class OutputRequestModel
    {
        public static string GenerateXmlRequest(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestModel request, string clientApiKey)
        {
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];

            var CoreProperties = Convertor.GetCoreProperties(dispatcherMessage, clientApiKey, logger);

            if (!string.IsNullOrWhiteSpace(request.CurrentBranch))
            {
                CoreProperties.CurrentBranch = request.CurrentBranch;
            }

            Validations.CheckPeriodDateList(request);
            var checkListItemsResult = Convertor.CheckListItems(request);
            Validations.CheckAccessToken(dispatcherMessage, logger);

            string currentDate = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("CurrentDate"))
            {
                if (SystemSettings.RequestManagerOptions.GrantAccessAutomatically)
                {
                    currentDate = dispatcherMessage.RequestHeaders["CurrentDate"].First();
                    currentDate = $@"currentDate=""{currentDate}""";
                }
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                        <usecases username=""{CoreProperties.UserName}"" password=""{CoreProperties.Password}"" ip=""{ip}"" currentBranch=""{CoreProperties.CurrentBranch}"">
                                            <usecase name= ""create-to-grant-loanFile"" transactionId=""{request.TransactionId}"" {currentDate}>
                                                <parameter key=""customerNumber"" value=""{request.CustomerNumber}""/>
                                                <parameter key=""loanTypeCode"" value=""{request.LoanTypeCode}""/>
                                                <parameter key=""economicalSectionCode"" value=""{request.EconomicalSectionCode}""/>
                                                <parameter key=""amount"" value=""{request.Amount}""/>
                                                <parameter key=""duration"" value=""{request.Duration}""/>
                                                <parameter key=""grantDepositNumber"" value=""{request.GrantDepositNumber}""/>
                                                <parameter key=""description"" value=""{request.Description}""/>
                                                <parameter key=""guarantor"" value=""{checkListItemsResult.Guarantor}""/>
                                                <parameter key=""guaranteePercent"" value=""{checkListItemsResult.GuaranteePercent}""/>
                                                <parameter key=""assuranceSerial"" value=""{checkListItemsResult.AssuranceSerial}""/>
                                                <parameter key=""assuranceUsedCost"" value=""{checkListItemsResult.AssuranceUsedCost}""/>
                                                <parameter key=""installmentCount"" value=""{checkListItemsResult.InstallmentCount}""/>
                                                <parameter key=""installmentPeriod"" value=""{checkListItemsResult.InstallmentPeriod}""/>
                                                <parameter key=""periodAmount"" value=""{checkListItemsResult.PeriodAmount}""/>
                                                <parameter key=""periodInterest"" value=""{checkListItemsResult.PeriodInterest}""/>
                                                <parameter key=""periodDate"" value=""{checkListItemsResult.PeriodDate}""/>
                                                <parameter key=""specialSanctionNumber"" value=""{request.SpecialSanctionNumber}""/>
                                                <parameter key=""approvalRefrence"" value=""{request.ApprovalReference}""/>
                                                <parameter key=""sanctionDuration"" value=""{request.SanctionDuration}""/>
                                                <parameter key=""reasonTypeCode"" value=""{request.ReasonTypeCode}""/>
                                                <parameter key=""resourceCode"" value=""{request.ResourceCode}""/>
                                                <parameter key=""currencySwiftCode"" value=""{request.CurrencySwiftCode}""/>
                                                <parameter key=""inquiryNumber"" value=""{request.InquiryNumber}""/>
                                                <parameter key=""dontNeedInquiryNumber"" value=""{request.DontNeedInquiryNumber.ToString()?.ToLower()}""/>
                                                <parameter key=""grantAmount"" value=""{request.GrantAmount}""/>
                                                <parameter key=""grantEffectiveDate"" value=""{request.GrantEffectiveDate}""/>
                                                <parameter key=""isProgressive"" value=""{request.IsProgressive?.ToString()?.ToLower()}""/>
                                                <parameter key=""breakPeriod"" value=""{request.BreakPeriod}""/>
                                                <parameter key=""preferedRate"" value=""{request.PreferedRate}""/>
                                                <parameter key=""useType"" value=""{request.UseType}""/>
                                                <parameter key=""consumptionPlaceCode"" value=""{request.ConsumptionPlaceCode}""/>
                                                <parameter key=""isicEconomicalSection"" value=""{request.IsicEconomicalSection}""/>
                                                <parameter key=""isicSubEconomicalSection"" value=""{request.IsicSubEconomicalSection}""/>
                                                <parameter key=""grantConditionTitle"" value=""{request.GrantConditionTitle}""/>
                                                <parameter key=""accountNumber"" value=""{request.AccountNumber}""/>
                                                <parameter key=""manualId"" value=""{request.ManualId}""/>
                                                <parameter key=""depositNumber"" value=""{request.DepositNumber}""/>
                                                <parameter key=""ruleDepositNumber"" value=""{request.RuleDepositNumber}""/>
                                                <parameter key=""rate"" value=""{request.Rate}""/>
                                                <parameter key=""bonusRate"" value=""{request.BonusRate}""/>
                                                <parameter key=""loanFileDayDuration"" value=""{request.LoanFileDayDuration}""/>
                                                <parameter key=""startDepositDate"" value=""{request.StartDepositDate}""/>
                                                <parameter key=""endDepositDate"" value=""{request.EndDepositDate}""/>
                                                <parameter key=""assuranceTypeCode"" value=""{request.AssuranceTypeCode}""/>
                                                <parameter key=""assuranceTypeDescription"" value=""{request.AssuranceTypeDescription}""/>
                                                <parameter key=""assuranceTypePercent"" value=""{request.AssuranceTypePercent}""/>
                                                <parameter key=""insureBankTopic"" value=""{request.InsureBankTopic}""/>
                                                <parameter key=""insureCompanyTopic"" value=""{request.InsureCompanyTopic}""/>
                                                <parameter key=""insureBankShare"" value=""{request.InsureBankShare}""/>
                                                <parameter key=""insureCompanyShare"" value=""{request.InsureCompanyShare}""/>
                                                <parameter key=""location"" value=""{request.Location}""/>
                                                <parameter key=""hasLifeInsurance"" value=""{request.HasLifeInsurance}""/>
                                                <parameter key=""lifeInsuranceCompanyCode"" value=""{request.LifeInsuranceCompanyCode}""/>
                                                <parameter key=""lifeInsuranceTaxDepositNumber"" value=""{request.LifeInsuranceTaxDepositNumber}""/>
                                                <parameter key=""exceptionCode"" value=""{request.ExceptionCode}""/>
                                                {Generator.AddOptionalTag(checkListItemsResult.PeriodIncomeAmount, checkListItemsResult.PeriodIncomeIndex, checkListItemsResult.IncomeInstallmentCount, checkListItemsResult.IncomeRate, checkListItemsResult.NonCashIncomeAmount)}
                                                <parameter key=""insureCompanyDepositNumber"" value=""{request.InsureCompanyDepositNumber}""/>
                                                <parameter key=""periodGovernmentInterest"" value=""{request.PeriodGovernmentInterest}""/>
                                                <parameter key=""contractTypeCode"" value=""{request.ContractTypeCode}""/>
                                                <parameter key=""subsidyDepositNumber"" value=""{request.SubsidyDepositNumber}""/>
                                                <parameter key=""secondaryTypeCode"" value=""{request.SecondaryTypeCode}""/>
                                                <parameter key=""sectionCode"" value=""{request.SectionCode}""/>
                                                <parameter key=""breakPeriodToMonth"" value=""{request.BreakPeriodToMonth}""/>
                                                <parameter key=""governmentLoanInterestRate"" value=""{request.GovernmentLoanInterestRate}""/>
                                                <parameter key=""customerLoanInterestRate"" value=""{request.CustomerLoanInterestRate}""/>
                                                <parameter key=""iban"" value=""{request.Iban}""/>
                                                <parameter key=""mainResource"" value=""{request.MainResource}""/>
                                                <parameter key=""paymentResource"" value=""{request.PaymentResource}""/>
                                                <parameter key=""vojoohType"" value=""{request.VojoohType}""/>
                                                {AddEmptyGrantDepositNumber(request)}
                                                <parameter key=""stepName"" value=""{request.StepName}""/>
                                                <parameter key=""consumptionEconomicalSectionCode"" value=""{request.ConsumptionEconomicalSectionCode}""/>
                                                <parameter key=""loanFileNumber"" value=""{request.LoanFileNumber}""/>
                                                <parameter key=""requestNumberForSamat"" value=""{request.RequestNumberForSamat}""/>
                                                </usecase>
                                                </usecases>
                                                </list>";
        }

        private static object AddEmptyGrantDepositNumber(InputRequestModel request)
        {
            return request.EmptyGrantDepositNumber.HasValue ? @$"<parameter key=""emptyGrantDepositNumber"" value=""{request.EmptyGrantDepositNumber}""/>" : "";
        }
    }
}
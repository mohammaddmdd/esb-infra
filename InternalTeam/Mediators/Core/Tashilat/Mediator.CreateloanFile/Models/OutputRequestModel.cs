using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.CreateloanFile.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, RequestModel requestItem)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return
$@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""create-loanFile"">
            <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}""/>
            <parameter key=""ltCode"" value=""{requestItem.FacilityCode}""/>
            <parameter key=""esCode"" value=""{requestItem.EconomicCode}""/>
            <parameter key=""amount"" value=""{requestItem.Amount}""/>
            <parameter key=""reasonTypeCode"" value=""{requestItem.ReasonTypeCode}""/>
            <parameter key=""currency"" value=""{requestItem.Currency}""/>
            <parameter key=""duration"" value=""{requestItem.Duration}""/>
            <parameter key=""grantDepositNumber"" value=""{requestItem.GrantDepositNumber}""/>
            <parameter key=""grantConditionTitle"" value=""{requestItem.GrantConditionTitle}""/>
            <parameter key=""description"" value=""{requestItem.Description}""/>
            {AddOptionalTagParameters(requestItem)}
        </usecase>
    </usecases>
</list>";
        }

        private static string AddOptionalTagParameters(RequestModel requestItem)
        {
            StringBuilder tagParameters = new();

            if (requestItem.Guarantor.AnyNotNull())
            {
                var guarantor = string.Join("#", requestItem.Guarantor);
                tagParameters.AppendLine($@"<parameter key=""guarantor"" value=""{guarantor}""/>");
            }

            if (requestItem.BreakPeriod.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""breakPeriod"" value=""{requestItem.BreakPeriod}""/>");
            }

            if (requestItem.InstallmentCount.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""installmentCount"" value=""{requestItem.InstallmentCount}""/>");
            }

            if (requestItem.InstallmentPeriod.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""installmentPeriod"" value=""{requestItem.InstallmentPeriod}""/>");
            }

            if (requestItem.GuaranteePercent.AnyNotNull())
            {
                var guaranteePercent = string.Join("#", requestItem.GuaranteePercent);
                tagParameters.AppendLine($@"<parameter key=""guaranteePercent"" value=""{guaranteePercent}""/>");
            }

            if (requestItem.PeriodAmount.AnyNotNull())
            {
                var periodAmount = string.Join("#", requestItem.PeriodAmount);
                tagParameters.AppendLine($@"<parameter key=""periodAmount"" value=""{periodAmount}""/>");
            }

            if (requestItem.Interest.AnyNotNull())
            {
                var interest = string.Join("#", requestItem.Interest);
                tagParameters.AppendLine($@"<parameter key=""interest"" value=""{interest}""/>");
            }

            if (requestItem.Date.AnyNotNull())
            {
                var date = string.Join("#", requestItem.Date);
                tagParameters.AppendLine($@"<parameter key=""date"" value=""{date}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.ResourceCode))
            {
                tagParameters.AppendLine($@"<parameter key=""resourceCode"" value=""{requestItem.ResourceCode}""/>");
            }

            if (requestItem.IsProgressive.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""isProgressive"" value=""{requestItem.IsProgressive.ToString().ToLower()}""/>");
            }

            if (requestItem.PreferedRate.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""preferedRate"" value=""{requestItem.PreferedRate}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.DepositNumber))
            {
                tagParameters.AppendLine($@"<parameter key=""depositNumber"" value=""{requestItem.DepositNumber}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.RuleDepositNumber))
            {
                tagParameters.AppendLine($@"<parameter key=""ruleDepositNumber"" value=""{requestItem.RuleDepositNumber}""/>");
            }

            if (requestItem.Rate.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""rate"" value=""{requestItem.Rate}""/>");
            }

            if (requestItem.BonusRate.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""bonusRate"" value=""{requestItem.BonusRate}""/>");
            }

            if (requestItem.LoanFileDayDuration.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""loanFileDayDuration"" value=""{requestItem.LoanFileDayDuration}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.EndDepositDate))
            {
                tagParameters.AppendLine($@"<parameter key=""endDepositDate"" value=""{requestItem.EndDepositDate}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.StartDepositDate))
            {
                tagParameters.AppendLine($@"<parameter key=""startDepositDate"" value=""{requestItem.StartDepositDate}""/>");
            }

            if (requestItem.ContractTypeCode.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""contractTypeCode"" value=""{requestItem.ContractTypeCode}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.Location))
            {
                tagParameters.AppendLine($@"<parameter key=""Location"" value=""{requestItem.Location}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.SecondaryTypeCode))
            {
                tagParameters.AppendLine($@"<parameter key=""secondaryTypeCode"" value=""{requestItem.SecondaryTypeCode}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.SectionCode))
            {
                tagParameters.AppendLine($@"<parameter key=""sectionCode"" value=""{requestItem.SectionCode}""/>");
            }

            if (requestItem.BreakPeriodToMonth.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""breakPeriodToMonth"" value=""{requestItem.BreakPeriodToMonth}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.MainResource))
            {
                tagParameters.AppendLine($@"<parameter key=""mainResource"" value=""{requestItem.MainResource}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.PaymentResource))
            {
                tagParameters.AppendLine($@"<parameter key=""paymentResource"" value=""{requestItem.PaymentResource}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.VojoohType))
            {
                tagParameters.AppendLine($@"<parameter key=""vojoohType"" value=""{requestItem.VojoohType}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.ManualId))
            {
                tagParameters.AppendLine($@"<parameter key=""manualId"" value=""{requestItem.ManualId}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.ThirdPartyDepositNumber))
            {
                tagParameters.AppendLine($@"<parameter key=""thirdPartyDepositNumber"" value=""{requestItem.ThirdPartyDepositNumber}""/>");
            }

            if (!string.IsNullOrWhiteSpace(requestItem.Percent))
            {
                tagParameters.AppendLine($@"<parameter key=""percent"" value=""{requestItem.Percent}""/>");
            }

            if (requestItem.AddedRound.HasValue)
            {
                tagParameters.AppendLine($@"<parameter key=""addedRound"" value=""{requestItem.AddedRound.ToString().ToLower()}""/>");
            }

            return tagParameters.ToString();
        }
    }
}

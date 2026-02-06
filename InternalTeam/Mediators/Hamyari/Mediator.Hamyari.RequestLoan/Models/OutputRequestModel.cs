using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Hamyari.RequestLoan.Models
{
    public class OutputRequestModel
    {
        public static void GenerateBodyByteRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (!requestModel.BankerAgent)
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey("CustomerNumber"))
                    dispatcherMessage.RequestHeaders.Add("CustomerNumber", new string[] { requestModel.CustomerNum });
                else
                    dispatcherMessage.RequestHeaders["CustomerNumber"] = new[] { requestModel.CustomerNum };

                if (dispatcherMessage.RequestHeaders.ContainsKey("PanelType"))
                    dispatcherMessage.RequestHeaders.Add("PanelType", new string[] { requestModel.PanelType });
                else
                    dispatcherMessage.RequestHeaders["PanelType"] = new[] { requestModel.PanelType };

                if (dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                    dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { requestModel.PanelType });
                else
                    dispatcherMessage.RequestHeaders["ClientIP"] = new[] { requestModel.PanelType };

                dispatcherMessage.EndPointModel.EndPointUri += "request/loan/customerattorney";

            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                    dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { requestModel.BankerCode });
                else
                    dispatcherMessage.RequestHeaders["BankerCode"] = new[] { requestModel.BankerCode };

                dispatcherMessage.EndPointModel.EndPointUri += "request/loan/bankerattorney";

            }

            dispatcherMessage.SecondaryBodyBytes = new
            {
                customerNumber = requestModel.CustomerNumber,
                depositNumber = requestModel.DepositNumber,
                economicSectionTypeCode = requestModel.EconomicSectionTypeCode,
                grantDepositNumber = requestModel.GrantDepositNumber,
                loanTypeCode = requestModel.LoanTypeCode,
                ruleDepositNumber = requestModel.RuleDepositNumber,
                grantConditionTypeCode = requestModel.GrantConditionTypeCode,
                loanScoreTypeCode = requestModel.LoanScoreTypeCode,
                resourceTypeCode = requestModel.ResourceTypeCode,
                reasonId = requestModel.ReasonId,
                amount = requestModel.Amount,
                duration = requestModel.Duration,
                breakPeriod = requestModel.BreakPeriod,
                description = requestModel.Description,
                lifeInsurance = requestModel.LifeInsurance,
                depositToOther = requestModel.DepositToOther,
                installmentCount = requestModel.InstallmentCount,
                installmentPeriod = requestModel.InstallmentPeriod,
                rate = requestModel.Rate,
                bonusRate = requestModel.BonusRate,
                manualCode = requestModel.ManualCode,
                loanWagePercent = requestModel.LoanWagePercent,
                requirementMoneyPercent = requestModel.RequirementMoneyPercent,
                validationCode = requestModel.ValidationCode,
                projectCode = requestModel.ProjectCode,
                loanThirdPartyDeposits = requestModel.BankerAgent? requestModel.LoanThirdPartyDeposits?.Select(x => new LoanThirdPartyDepositHamyari { depositNumber = x.DepositNumber, sharePercent = x.SharePercent }):null,
                referenceHamyarCode = requestModel.ReferenceHamyarCode,
                letterId = requestModel.LetterId,
            }.ToJson().ConvertToBytes();

        }
    }
}

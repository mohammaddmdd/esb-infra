using Mediator.In.Cms.CardAccountPaymentsList.Models;
using Mediator.In.Cms.CardAccountPaymentsList.Models.ResponseModels;
using Mediator.In.Cms.CardAccountPaymentsList.Models.ResultModels;
using System.Linq;

namespace Test.Unit.Mediators.Cms.CreditCard.CardAccountPaymentsList.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                CardHolderFullName = response.CardHolderFullName,
                CustomerNumber = response.CustomerNumber,
                CardPAN = response.CardPAN,
                PaymentsList = response.PaymentsList.Select(CreateResultPaymentsList).ToList()
            };
        }

        private static ResultPaymentsList CreateResultPaymentsList(ResponsePaymentsList data)
        {
            return new ResultPaymentsList()
            {
                BranchCode = data.BranchCode,
                CreditFeePaymentAmount = data.CreditFeePaymentAmt,
                CreditInterestPaymentAmount = data.CreditInterestPaymentAmt,
                CreditLateInterestPaymentAmount = data.CreditLateInterestPaymentAmt,
                CreditMainDebitPaymentAmount = data.CreditMainDebitPaymentAmt,
                CreditSurchargePaymentAmount = data.CreditSurchargePaymentAmt,
                DepositNumber = data.DepositNumber,
                DiscountAmount = data.DiscountAmt,
                ExtraPaymentAmount = data.ExtraPaymentAmt,
                InterestFacilityPaymentAmount = data.InterestFacilityPaymentAmt,
                MainFacilityPaymentAmount = data.MainFacilityPaymentAmt,
                PayerName = data.PayerName,
                PaymentDate = data.PaymentDate,
                PaymentType = data.PaymentType,
                SurchargeFacilityPaymentAmount = data.SurchargeFacilityPaymentAmt,
                TotalFacilityPaymentAmount = data.TotalFacilityPaymentAmt,
                TotalPaymentAmount = data.TotalPaymentAmt
            };
        }
    }
}
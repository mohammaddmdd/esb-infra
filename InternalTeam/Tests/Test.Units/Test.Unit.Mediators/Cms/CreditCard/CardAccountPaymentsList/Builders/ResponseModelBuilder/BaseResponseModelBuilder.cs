using Mediator.In.Cms.CardAccountPaymentsList.Models;
using Mediator.In.Cms.CardAccountPaymentsList.Models.ResponseModels;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.CreditCard.CardAccountPaymentsList.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response ValidBaseNullModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidBaseNullModel = BuildBaseNullModel();
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                CardHolderFullName = RandomGenerator.StringMaker.Get(),
                ServiceRsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                CardPAN = RandomGenerator.StringMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                PaymentsList = new List<ResponsePaymentsList>()
                {
                    new ResponsePaymentsList()
                    {
                        BranchCode = RandomGenerator.StringMaker.Get(),
                        CreditFeePaymentAmt =  RandomGenerator.StringMaker.Get(),
                        CreditInterestPaymentAmt = RandomGenerator.StringMaker.Get(),
                        CreditLateInterestPaymentAmt = RandomGenerator.StringMaker.Get(),
                        CreditMainDebitPaymentAmt = RandomGenerator.StringMaker.Get(),
                        CreditSurchargePaymentAmt = RandomGenerator.StringMaker.Get(),
                        DepositNumber = RandomGenerator.StringMaker.Get(),
                        DiscountAmt = RandomGenerator.StringMaker.Get(),
                        ExtraPaymentAmt = RandomGenerator.StringMaker.Get(),
                        InterestFacilityPaymentAmt = RandomGenerator.StringMaker.Get(),
                        MainFacilityPaymentAmt = RandomGenerator.StringMaker.Get(),
                        PayerName = RandomGenerator.StringMaker.Get(),
                        PaymentDate = RandomGenerator.StringMaker.Get(),
                        PaymentType = RandomGenerator.IntegerMaker.Get(),
                        SurchargeFacilityPaymentAmt = RandomGenerator.StringMaker.Get(),
                        TotalFacilityPaymentAmt = RandomGenerator.StringMaker.Get(),
                        TotalPaymentAmt = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        private static Response BuildBaseNullModel()
        {
            return new Response()
            {
                CardHolderFullName = null,
                ServiceRsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ServiceRsCodeString = null,
                CardPAN = null,
                CustomerNumber = null,
                Message = null,
                PaymentsList = new List<ResponsePaymentsList>()
                {
                    new ResponsePaymentsList()
                    {
                        BranchCode = null,
                        CreditFeePaymentAmt =  null,
                        CreditInterestPaymentAmt = null,
                        CreditLateInterestPaymentAmt = null,
                        CreditMainDebitPaymentAmt =null,
                        CreditSurchargePaymentAmt = null,
                        DepositNumber = null,
                        DiscountAmt =null,
                        ExtraPaymentAmt = null,
                        InterestFacilityPaymentAmt = null,
                        MainFacilityPaymentAmt = null,
                        PayerName = null,
                        PaymentDate = null,
                        PaymentType = null,
                        SurchargeFacilityPaymentAmt = null,
                        TotalFacilityPaymentAmt = null,
                        TotalPaymentAmt = null
                    }
                }
            };
        }
    }
}
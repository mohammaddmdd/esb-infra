using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetLoanInstallments.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public static Mediator.In.ModernBanking.GetLoanInstallments.Models.ResponseModelSuccess  SuccessModel { get; }

        static ResponseModelBuilderSuccess()
        {
            SuccessModel = BuildValidModel();
        }
        public static TheoryData<InputTest> ValidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidModel().ToJson())
                };

                return theoryData;
            }

        }

        private static Mediator.In.ModernBanking.GetLoanInstallments.Models.ResponseModelSuccess BuildValidModel()
        {
            return new Mediator.In.ModernBanking.GetLoanInstallments.Models.ResponseModelSuccess()
            {
                InstallmentsCount = RandomGenerator.IntegerMaker.Get(),
                IsPaid = RandomGenerator.BoolMaker.Get(),
                InstallmentsPageSize = RandomGenerator.IntegerMaker.Get(),
                Installments = new List<Mediator.In.ModernBanking.GetLoanInstallments.Models.Installment>()
                {
                    new Mediator.In.ModernBanking.GetLoanInstallments.Models.Installment()
                    {
                        Amount = RandomGenerator.DecimalMaker.Get(),
                        DateOfInstallment = RandomGenerator.StringMaker.Get(),
                        DateOfInstallmentObject = RandomGenerator.StringMaker.Get(),
                        InstallmentPayments = new List<Mediator.In.ModernBanking.GetLoanInstallments.Models.InstallmentPayments>()
                        {
                           new Mediator.In.ModernBanking.GetLoanInstallments.Models.InstallmentPayments()
                           {
                               Amount= RandomGenerator.DecimalMaker.Get(),
                               Date= RandomGenerator.StringMaker.Get(),
                               Interest= RandomGenerator.DecimalMaker.Get(),
                               PaymentForType =RandomGenerator.StringMaker.Get(),
                               Penalty= RandomGenerator.DecimalMaker.Get(),
                           }
                        },
                        InterestAmount= RandomGenerator.DecimalMaker.Get(),
                        IsDelayedPayment = RandomGenerator.BoolMaker.Get(),
                        MainAmount= RandomGenerator.DecimalMaker.Get(),
                        MainPenalty= RandomGenerator.DecimalMaker.Get(),
                        PayAmount= RandomGenerator.DecimalMaker.Get(),
                        RemainInstallmentAmount= RandomGenerator.DecimalMaker.Get(),
                        RemainPenalty= RandomGenerator.DecimalMaker.Get(),
                        RowNum= RandomGenerator.IntegerMaker.Get(),
                        Status= RandomGenerator.StringMaker.Get(), 
                        TotalRemain= RandomGenerator.DecimalMaker.Get(),    
                    }
                }
            };
        }
    }
}

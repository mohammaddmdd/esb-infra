using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                Amount = RandomGenerator.DecimalMaker.Get(),
                RequestedBranchCode = RandomGenerator.StringMaker.GetNumeric(3),
                PayeeDepositNumber = RandomGenerator.StringMaker.Get(),
                PayeeDepositBillNumber = RandomGenerator.StringMaker.Get(),
                CauseTypeCode = RandomGenerator.StringMaker.Get(),
                DarVajh = RandomGenerator.StringMaker.Get(),
                AcquireDepositNumber = RandomGenerator.StringMaker.Get(),
                CommissionDepositNumber = RandomGenerator.StringMaker.Get(),
                CommissionDepositBillNumber = RandomGenerator.StringMaker.Get(),
                AcquireBankCode = RandomGenerator.StringMaker.Get(),
                AcquireBranchCode = RandomGenerator.StringMaker.GetNumeric(3),
                Identifier = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Cheque.ExternalChequeDeposit.Models;

namespace Test.Unit.Mediators.Core.Cheque.ExternalChequeDeposit.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                SayadId = RandomGenerator.StringMaker.Get(),
                ChequeNumber = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.GetNumeric(10),
                ChequeDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ChequeType = RandomGenerator.StringMaker.Get(),
                ChequeMedia = RandomGenerator.StringMaker.Get(),
                AcquireDepositNumber = RandomGenerator.StringMaker.Get(),
                CarrierNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                CarrierNationality = RandomGenerator.StringMaker.Get(),
                RearImage = RandomGenerator.StringMaker.Get(),
                FrontImage = RandomGenerator.StringMaker.Get(),
                AcquireBranchCode = RandomGenerator.StringMaker.Get(),
                CanBouncedCheque = RandomGenerator.BoolMaker.Get(),
                OwnerTypeCode = RandomGenerator.StringMaker.Get(),
                OwnerNationalityCode = RandomGenerator.StringMaker.Get(),
                OwnerIdentifierCode = RandomGenerator.StringMaker.Get(),
                OwnerIban = RandomGenerator.StringMaker.Get(),
                OwnerBankCode = RandomGenerator.StringMaker.Get(),
                OwnerBranchCode = RandomGenerator.StringMaker.Get(),
                IsGovernmentChequeAcquire = RandomGenerator.BoolMaker.Get(),
                Acquires = new System.Collections.Generic.List<Acquire>(){
               new Acquire() {
                   RealCustomer = RandomGenerator.BoolMaker.Get(),
                   NationalityCode = RandomGenerator.StringMaker.Get(),
                   NationalCode = RandomGenerator.StringMaker.Get(),
                   ShahabCode = RandomGenerator.StringMaker.Get(16)
               } }
            };
        }
    }
}

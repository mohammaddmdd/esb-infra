using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.IssuableChequeIssuance.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.IssuableChequeIssuance.Builders.RequestModelBuilders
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
                HolderType = RandomGenerator.StringMaker.Get(),
                DarVajh = RandomGenerator.StringMaker.Get(),
                AcquireDepositNumber = RandomGenerator.StringMaker.Get(),
                AcquireDepositBillNumber = RandomGenerator.StringMaker.Get(),
                AcquireIban = RandomGenerator.StringMaker.Get(),
                CommissionDepositNumber = RandomGenerator.StringMaker.Get(),
                CommissionDepositBillNumber = RandomGenerator.StringMaker.Get(),
                ApplicantName = RandomGenerator.StringMaker.Get(),
                ApplicantLastName = RandomGenerator.StringMaker.Get(),
                ApplicantNationalCode = RandomGenerator.StringMaker.Get(),
                ApplicantShahabCode = RandomGenerator.StringMaker.Get(),
                ApplicantNationalityIsoCode = RandomGenerator.StringMaker.Get(),
                ApplicantRealCustomer = RandomGenerator.BoolMaker.Get(),
                LawyerName = RandomGenerator.StringMaker.Get(),
                LawyerLastName = RandomGenerator.StringMaker.Get(),
                LawyerNationalCode = RandomGenerator.StringMaker.Get(),
                LawyerShahabCode = RandomGenerator.StringMaker.Get(),
                LawyerNationalityIsoCode = RandomGenerator.StringMaker.Get(),
                Identifier = RandomGenerator.StringMaker.Get(),
                LawyerRealCustomer = RandomGenerator.StringMaker.Get(),
                AcquireInfos = new System.Collections.Generic.List<Models.InputRequestModel.InputAcquireInfoTest>()
                {
                    new Models.InputRequestModel.InputAcquireInfoTest()
                    {
                        FirstName = RandomGenerator.StringMaker.Get(),
                        LastName = RandomGenerator.StringMaker.Get(),
                        NationalCode = RandomGenerator.StringMaker.Get(),
                        NationalityCode = RandomGenerator.StringMaker.Get(),
                        RealCustomer = RandomGenerator.BoolMaker.Get(),
                        ShahabCode = RandomGenerator.StringMaker.Get(),
                    }
                },
            };
        }
    }
}

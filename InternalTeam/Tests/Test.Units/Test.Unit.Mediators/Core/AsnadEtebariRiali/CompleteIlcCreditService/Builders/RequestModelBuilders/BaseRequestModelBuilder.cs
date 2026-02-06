using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Builders.RequestModelBuilders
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
                ConfirmInstructionsId = RandomGenerator.LongMaker.Get(),
                AvailableWithId = RandomGenerator.LongMaker.Get(),
                DestinationCity = RandomGenerator.LongMaker.Get(),
                StartingCity = RandomGenerator.LongMaker.Get(),
                SupplierResourcesId = RandomGenerator.LongMaker.Get(),
                TraitId = RandomGenerator.LongMaker.Get(),
                GuaranteePercent = RandomGenerator.StringMaker.GetNumeric(100),
                InterPaymentPercent = RandomGenerator.StringMaker.GetNumeric(100),
                LcProductWorth = RandomGenerator.StringMaker.GetNumeric(100),
                PrePaymentPercent = RandomGenerator.StringMaker.GetNumeric(100),
                CreditNumber = RandomGenerator.StringMaker.Get(),
                AdvisingAdvisorCode = RandomGenerator.StringMaker.Get(),
                BeneficiaryAddress = RandomGenerator.StringMaker.Get(),
                BeneficiaryLastName = RandomGenerator.StringMaker.Get(),
                BeneficiaryName = RandomGenerator.StringMaker.Get(),
                BeneficiaryType = RandomGenerator.StringMaker.Get(),
                Comment = RandomGenerator.StringMaker.Get(),
                CostsDetail = RandomGenerator.StringMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                DepositNumberInEmployerBank = RandomGenerator.StringMaker.Get(),
                DurablePaymentDetails = RandomGenerator.StringMaker.Get(),
                EconomicalCode = RandomGenerator.StringMaker.Get(),
                EndDate = RandomGenerator.StringMaker.Get(),
                GuarantorCustomerNumber = RandomGenerator.StringMaker.Get(),
                Iban = RandomGenerator.StringMaker.Get(),
                InsuranceExpireDate = RandomGenerator.StringMaker.Get(),
                InsuranceNumber = RandomGenerator.StringMaker.Get(),
                ISICCode = RandomGenerator.StringMaker.Get(),
                NationalCode = RandomGenerator.StringMaker.Get(),
                OpenerAdvisorCode = RandomGenerator.StringMaker.Get(),
                PerformaEndDate = RandomGenerator.StringMaker.Get(),
                PerformaNumber = RandomGenerator.StringMaker.Get(),
                PerformaStartDate = RandomGenerator.StringMaker.Get(),
                ProducerInfo = RandomGenerator.StringMaker.Get(),
                ProductDescription = RandomGenerator.StringMaker.Get(),
                ProductReceivePlace = RandomGenerator.StringMaker.Get(),
                ReceiverBranchCode = RandomGenerator.StringMaker.Get(),
                StartDate = RandomGenerator.StringMaker.Get(),
                TotalDestinationPlace = RandomGenerator.StringMaker.Get(),
                TransportDays = RandomGenerator.StringMaker.Get(),
                UcVersion = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
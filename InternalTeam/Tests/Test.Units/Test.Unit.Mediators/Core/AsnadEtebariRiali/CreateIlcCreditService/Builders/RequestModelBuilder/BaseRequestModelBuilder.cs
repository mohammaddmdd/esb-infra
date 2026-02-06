using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CreateIlcCreditService.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CreateIlcCreditService.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                CreditTypeCode = RandomGenerator.StringMaker.Get(),
                OperationalBranchCode = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                StartDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                EndDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                PrePaymentPercent = RandomGenerator.StringMaker.GetNumeric(10),
                InterPaymentPercent = RandomGenerator.StringMaker.GetNumeric(10),
                EconomicalCode = RandomGenerator.StringMaker.Get(),
                ISICCode = RandomGenerator.StringMaker.Get(),
                InsuranceNumber = RandomGenerator.StringMaker.Get(),
                InsuranceExpireDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                LcProductWorth = RandomGenerator.StringMaker.GetNumeric(10),
                DepositNumberInEmployerBank = RandomGenerator.StringMaker.Get(),
                PerformaNumber = RandomGenerator.StringMaker.Get(),
                PerformaStartDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                PerformaEndDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ProductReceivePlace = RandomGenerator.StringMaker.Get(),
                TotalDestinationPlace = RandomGenerator.StringMaker.Get(),
                StartingCity = RandomGenerator.LongMaker.Get(),
                DestinationCity = RandomGenerator.LongMaker.Get(),
                OpenerAdvisorCode = RandomGenerator.StringMaker.Get(),
                AdvisingAdvisorCode = RandomGenerator.StringMaker.Get(),
                ReceiverBranchCode = RandomGenerator.StringMaker.Get(),
                SupplierResourcesId = RandomGenerator.LongMaker.Get(),
                ConfirmInstructionsId = RandomGenerator.LongMaker.Get(),
                TraitId = RandomGenerator.LongMaker.Get(),
                AvailableWithId = RandomGenerator.LongMaker.Get(),
                TransportDays = RandomGenerator.StringMaker.Get(),
                UcVersion = RandomGenerator.StringMaker.Get(),
                BeneficiaryType = RandomGenerator.StringMaker.Get(),
                BeneficiaryName = RandomGenerator.StringMaker.Get(),
                BeneficiaryLastName = RandomGenerator.StringMaker.Get(),
                IbanNumber = RandomGenerator.StringMaker.Get(),
                BeneficiaryAddress = RandomGenerator.StringMaker.Get(),
                ProducerInfo = RandomGenerator.StringMaker.Get(),
                Comment = RandomGenerator.StringMaker.Get(),
                DurablePaymentDetails = RandomGenerator.StringMaker.Get(),
                CostsDetail = RandomGenerator.StringMaker.Get(),
                ProductDescription = RandomGenerator.StringMaker.Get(),
                MultipleTransportable = RandomGenerator.BoolMaker.Get(),
                GuaranteePercent = RandomGenerator.StringMaker.Get(),
                GuarantorCustomerNumber = RandomGenerator.StringMaker.Get(),
                NationalCode = RandomGenerator.StringMaker.Get()
            };
        }

        public static InputTest SuccessModel
        {
            get
            {
                return InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson());
            }
        }
    }
}

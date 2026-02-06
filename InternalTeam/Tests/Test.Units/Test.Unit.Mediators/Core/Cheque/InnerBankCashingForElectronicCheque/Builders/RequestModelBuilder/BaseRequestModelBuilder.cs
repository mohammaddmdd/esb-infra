using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Builders.RequestModelBuilder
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
                SayadId = RandomGenerator.StringMaker.Get(),
                SerialNo = RandomGenerator.StringMaker.Get(),
                FromIban = RandomGenerator.StringMaker.Get(),
                CashingAmount = RandomGenerator.StringMaker.GetNumeric(2),
                CashingDueDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ChequeType = RandomGenerator.IntegerMaker.Get(),
                ChequeMedia = RandomGenerator.IntegerMaker.Get(),
                HolderShahabId = RandomGenerator.ListMaker.GetString(),
                HolderIdCode = RandomGenerator.ListMaker.GetString(),
                HolderIdentifierType = RandomGenerator.ListMaker.GetInt(),
                HolderDepositNumber = RandomGenerator.StringMaker.Get(),
                BounceCheque = RandomGenerator.IntegerMaker.Get(),
                CarrierShahabId = RandomGenerator.StringMaker.Get(),
                CarrierIdCode = RandomGenerator.StringMaker.Get(),
                CarrierIdentifierType = RandomGenerator.IntegerMaker.Get()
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

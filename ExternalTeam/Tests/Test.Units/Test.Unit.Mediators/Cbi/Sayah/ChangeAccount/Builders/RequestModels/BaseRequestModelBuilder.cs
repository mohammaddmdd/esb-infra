using Mediator.Sayah.ChangeAccount.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.RequestModels
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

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

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                AccountCode = RandomGenerator.StringMaker.GetNumeric(10),
                DepositType = RandomGenerator.StringMaker.GetNumeric(3),
                BankCode = RandomGenerator.StringMaker.GetNumeric(3),
                ArzCode = RandomGenerator.StringMaker.Get(),
                AccountNature = RandomGenerator.StringMaker.GetNumeric(3),
                AccountType = RandomGenerator.StringMaker.GetNumeric(3),
                AccountState = RandomGenerator.StringMaker.GetNumeric(3),
                FollowCode = RandomGenerator.StringMaker.GetNumeric(10),
                SamatId = RandomGenerator.StringMaker.GetNumeric(10),
                ShebaId = RandomGenerator.StringMaker.GetNumeric(10),
                ShobeCode = RandomGenerator.StringMaker.GetNumeric(5),
                WithdrawalDeviceType = RandomGenerator.StringMaker.GetNumeric(3),
                ChangeDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                OpenDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd")
            };
        }
    }
}

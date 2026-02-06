using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models;

namespace Test.Unit.Mediators.Pod.Ipg.ListDeligationRuleBrief.Builders.RequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Id = RandomGenerator.LongMaker.Get(),
                DelegatorId = RandomGenerator.LongMaker.Get(),
                GuildCode = RandomGenerator.StringMaker.Get(),
                Wallet = RandomGenerator.StringMaker.Get(),
                PeriodCode = "DAY_PERIOD",
                FromStartDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss"),
                ToStartDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss"),
                FromExpireDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm"),
                //FromExpireDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss"),
                ToExpireDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss"),
                FromAmount = RandomGenerator.StringMaker.Get(),
                ToAmount = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.StringMaker.Get(),
                PermittedGuildCode = RandomGenerator.ListMaker.GetString(3).ToArray(),
                PermittedBusinessId = RandomGenerator.ListMaker.GetString(2).ToArray(),
                PermittedProductId = RandomGenerator.ListMaker.GetString(10).ToArray(),
                CurrencyCode = RandomGenerator.StringMaker.Get(),
                Offset = RandomGenerator.LongMaker.Get(),
                Size = RandomGenerator.LongMaker.Get(),
                FirstName = RandomGenerator.StringMaker.Get(),
                LastName = RandomGenerator.StringMaker.Get(),
                NationalCode = RandomGenerator.StringMaker.Get(),
                Hash = RandomGenerator.StringMaker.Get(),
                Active = RandomGenerator.StringMaker.Get(),
                Order = RandomGenerator.ListMaker.GetString(3).ToArray(),
                UserName = RandomGenerator.StringMaker.Get(),
                CellphoneNumber = RandomGenerator.StringMaker.Get(),
                Email = RandomGenerator.StringMaker.Get(),
                Default = RandomGenerator.StringMaker.Get(),
                CreditBlockId = RandomGenerator.StringMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

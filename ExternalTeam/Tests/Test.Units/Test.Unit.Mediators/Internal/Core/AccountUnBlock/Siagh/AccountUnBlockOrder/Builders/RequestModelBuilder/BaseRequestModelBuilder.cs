using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> SuccessfulModel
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
            return new InputRequest()
            {
                Organization = RandomGenerator.IntegerMaker.Get(1, 2).ToString(),
                LetterNumber = RandomGenerator.StringMaker.GetNumeric(16),
                //AccountNumber = RandomGenerator.StringMaker.GetNumeric(24),
                AccountNumber = "530570000102000002010004",
                BlockLetterNumber = RandomGenerator.StringMaker.GetNumeric(16),
                PersonType = RandomGenerator.IntegerMaker.Get(1, 4).ToString(),
                PersonCode = RandomGenerator.StringMaker.GetNumeric(6),
                IsReal = Faker.Boolean.Random(),
            };
        }
    }
}
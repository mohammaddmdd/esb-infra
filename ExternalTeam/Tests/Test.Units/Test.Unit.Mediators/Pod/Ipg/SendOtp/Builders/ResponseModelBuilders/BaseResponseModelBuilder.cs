using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.SendOtp.Models;

namespace Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidSuccessModel { get; }
        public static Response ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidSuccessModel.ToJson())
                };

                return theoryData;
            }
        }


        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }
        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                CodeLength = RandomGenerator.IntegerMaker.Get(1, 10),
                Error = string.Empty,
                ErrorDescription = string.Empty,
                ExpiresIn = RandomGenerator.IntegerMaker.Get(100, 120),
                Identity = Faker.Phone.Number().ToString(),
                SentBefore = Faker.Boolean.Random(),
                Type = RandomGenerator.StringMaker.Get(),
                UserId = null
            };
        }
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Error=RandomGenerator.StringMaker.Get(),
                ErrorDescription=Faker.Lorem.Sentence()
            };
        }
    }
}

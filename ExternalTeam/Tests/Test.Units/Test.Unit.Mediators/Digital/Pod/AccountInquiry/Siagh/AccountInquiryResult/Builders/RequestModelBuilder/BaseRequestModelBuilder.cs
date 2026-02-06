using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static PodInputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> ValidDataModel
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
        public static PodInputRequest BuildValidModel()
        {
            return new PodInputRequest()
            {
                AccountNumber = RandomGenerator.StringMaker.GetNumeric(24),
                IsReal = Faker.Boolean.Random(),
                LetterNumber = RandomGenerator.StringMaker.GetNumeric(16),
                Organization = RandomGenerator.IntegerMaker.Get(1,3).ToString(),
                PersonCode = RandomGenerator.StringMaker.GetNumeric(10),
                PersonType = RandomGenerator.IntegerMaker.Get(1, 4).ToString()
            };
        }
    }
}

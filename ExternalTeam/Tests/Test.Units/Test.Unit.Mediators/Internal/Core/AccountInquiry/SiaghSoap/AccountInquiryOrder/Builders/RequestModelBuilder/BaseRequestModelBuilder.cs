using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Ahkam.AccountInquiry.Order.Models.Enums;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InternalInputRequest ValidModel { get; }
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
        private static InternalInputRequest BuildValidModel()
        {
            return new InternalInputRequest()
            {
                AccountNumber = RandomGenerator.StringMaker.GetNumeric(24),
                IsReal = Faker.Boolean.Random(),
                LetterNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Organization = RandomGenerator.IntegerMaker.Get(1,3).ToString(),
                PersonCode = RandomGenerator.StringMaker.GetNumeric(6),
                PersonType = RandomGenerator.IntegerMaker.Get(1, 4).ToString()
            };
        }
    }
}

using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Models;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Shared;

namespace Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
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
            return new InputRequest()
            {
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                Action = RandomGenerator.StringMaker.GetNumeric(2),
                Amount = RandomGenerator.DecimalMaker.Get(),
                CardAcceptorEmail = Faker.Internet.Email(),
                CardAcceptorName = Faker.Name.FullName(),
                CardAcceptorTel = Faker.Phone.Number(),
                CardAcceptorUrl = Faker.Internet.Url(),
                GetOtpType = RandomGenerator.IntegerMaker.Get(1, 3),
                MobileNumber = RandomGenerator.StringMaker.GetNumeric(11),
                PayeeCard = RandomGenerator.StringMaker.GetNumeric(16),
                TerminalTypeCode = RandomGenerator.IntegerMaker.Get(10, 99)
            };
        }
    }
}

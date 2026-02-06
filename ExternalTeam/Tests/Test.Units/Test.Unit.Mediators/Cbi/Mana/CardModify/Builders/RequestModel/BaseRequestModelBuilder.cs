using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Builders.RequestModel
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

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
        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                State = RandomGenerator.StringMaker.Get(50),
                Accounts = RandomGenerator.StringMaker.Get(30),
                Code = RandomGenerator.LongMaker.Get(10, 9999999).ToString(),
                FirstName = RandomGenerator.PersonalInfoGenerator.FirstName(),
                Iban = RandomGenerator.StringMaker.GetNumeric(26),
                LastName = RandomGenerator.PersonalInfoGenerator.LastName(),
                MobileNumber = Generate8digit(),
                Pan = Generate8digit() + Generate8digit(),
                PersonType = RandomGenerator.IntegerMaker.Get(1, 9),
                Trace = RandomGenerator.IntegerMaker.Get(100, 100000).ToString(),
            };
        }
        private static string Generate8digit()
        {
            return RandomGenerator.LongMaker.Get(10000000, 99999999).ToString();
        }
    }
}
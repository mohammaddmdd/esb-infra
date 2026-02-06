using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.RequestModelBuilder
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
        public static TheoryData<string> SuccessString
        {
            get
            {
                var theoryData = new TheoryData<string>()
                {
                    "{\"PersonInfo\":{\"NationalId\": \"53998960110\",\"PersonType\": 1},\"RequestInfo\":\"9151711128\"}"
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                RequestInfo = RandomGenerator.StringMaker.GetNumeric(7),
                PersonInfo = new PersonInfo()
                {
                    NationalId = RandomGenerator.StringMaker.GetNumeric(10),
                    PersonType = RandomGenerator.IntegerMaker.Get()
                }
            };
        }
    }
}

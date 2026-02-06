using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequesByPersonInfo.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        public static string StringValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            StringValidModel = BuildStringValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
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

        public static TheoryData<InputTest> StringSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, StringValidModel)
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                PersonInfo = new PersonInfo
                {
                    NationalId = RandomGenerator.StringMaker.Get(),
                    PersonType = RandomGenerator.IntegerMaker.Get()
                },
                RequestInfo = RandomGenerator.StringMaker.Get()
            };
        }

        private static string BuildStringValidModel()
        {
            return $@"{{
                        ""PersonInfo"": {{
                            ""NationalId"": ""{RandomGenerator.StringMaker.Get()}"",
                            ""PersonType"": {RandomGenerator.IntegerMaker.Get()}
                                           }},
                        ""RequestInfo"": ""{RandomGenerator.StringMaker.Get()}""
                      }}";
        }
    }
}

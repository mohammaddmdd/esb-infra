using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models;

namespace Test.Unit.Mediators.Cbi.Simata.MyPromissoryInquery.Builders.RequestModelBuilder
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
                NationalNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ClientInfo = RandomGenerator.StringMaker.Get()
            };
        }

        private static string BuildStringValidModel()
        {
            return $@"{{
                        ""NationalNumber"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                        ""ClientInfo"": ""{RandomGenerator.StringMaker.Get()}""
                      }}";
        }
    }
}

using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Sepordeh.CheckInputIsPod.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.CheckInputIsPod.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
        public static InputRequestTest InValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            InValidModel = BuildInValidModel();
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
        public static TheoryData<InputTest> UnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },InValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                Iban = RandomGenerator.StringMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
            };
        }
        private static InputRequestTest BuildInValidModel()
        {
            return new InputRequestTest()
            {
               
            };
        }
    }
}

using Mediator.Ex.IntelligentQManaging.USSDService.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.RequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };
                return theoryData;
            }
        }
        public static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                PhoneNumber=RandomGenerator.StringMaker.Get(),
                Branch=RandomGenerator.StringMaker.Get()
            };
        }
    }
}

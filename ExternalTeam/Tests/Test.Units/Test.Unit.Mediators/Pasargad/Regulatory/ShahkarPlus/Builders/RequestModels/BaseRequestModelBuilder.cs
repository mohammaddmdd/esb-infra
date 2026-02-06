using Mediator.ShahkarPlus.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pasargad.Regulatory.ShahkarPlus.Builders.RequestModels
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidShahkarModel { get; }
        
        static BaseRequestModelBuilder()
        {
            ValidShahkarModel = BuildValidShahkarModel();
        }

        public static TheoryData<InputTest> ValidShahkar
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidShahkarModel.ToJson())
                };

                return theoryData;
            }
        }     

        private static InputRequest BuildValidShahkarModel()
        {
            return new InputRequest
            {
                RequestId = RandomGenerator.StringMaker.GetNumeric(10),
                ServiceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ServiceType = RandomGenerator.IntegerMaker.Get(),
                IdentificationType = RandomGenerator.IntegerMaker.Get(),
                IdentificationNo = RandomGenerator.StringMaker.GetNumeric(10),
                Value1 = RandomGenerator.StringMaker.Get(),
                Value2 = RandomGenerator.StringMaker.Get(),
                Value3 = RandomGenerator.StringMaker.Get(),
                Value4 = RandomGenerator.StringMaker.Get(),
                Value5 = RandomGenerator.StringMaker.Get(),
                Value6 = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

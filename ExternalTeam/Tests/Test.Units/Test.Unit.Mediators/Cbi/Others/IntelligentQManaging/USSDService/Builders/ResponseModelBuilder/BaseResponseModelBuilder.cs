using Mediator.Ex.IntelligentQManaging.USSDService.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }
        public static Response FailedModel { get; }
        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
            FailedModel = BuildFailedModel();
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.SuccessResult.ToSafeInt()},ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        
        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Name = RandomGenerator.StringMaker.Get(),
                Branch = RandomGenerator.StringMaker.Get(),
                Number = RandomGenerator.StringMaker.Get(),
                Date = RandomGenerator.StringMaker.Get(),
                WaitingTime = RandomGenerator.StringMaker.Get(),
                PeopleInLine = RandomGenerator.StringMaker.Get(),
                Error = "0"
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {               
                Error = "در حال حاضر خدمات شماره 1 غیرفعال می باشد"
            };
        }
    }
}

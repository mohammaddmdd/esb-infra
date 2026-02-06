using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.Ott.Models;

namespace Test.Unit.Mediators.Pod.Ipg.Ott.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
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

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = RandomGenerator.IntegerMaker.Get(0, 10),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.IntegerMaker.Get(0, 10),
                Message = RandomGenerator.StringMaker.Get(),
                Count = RandomGenerator.IntegerMaker.Get(1, 15),
                Ott = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

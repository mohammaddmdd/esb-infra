using Mediator.Ex.Hoda.StartAuth.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Hoda.StartAuth.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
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
                SpReqId = "C5163-Eaf0fb8d5840d438b81cc1108201a249b-2518",
                ServiceId = RandomGenerator.LongMaker.Get(),
                CallBackUrl = "http_//91.98.116.26:8083/hooda-sample/sampleResultPage",
                LoaID = RandomGenerator.IntegerMaker.Get()
            };
        }
    }
}

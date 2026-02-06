using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Cbi.PodIbanInquiry.Order.Models;


namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequest ValidNotPodModel { get; }
        public static InputRequest ValidPodModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidNotPodModel = BuildValidNotPodModel();
            ValidPodModel = BuildValidPodModel();
        }
        public static TheoryData<InputTest> SuccessNotPodModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidNotPodModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessPodModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidPodModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidNotPodModel()
        {
            return new InputRequest()
            {
                Iban = RandomGenerator.StringMaker.Get(26),
                OriginalKey = RandomGenerator.StringMaker.GetNumeric(10),
                ApplicantBicCode = RandomGenerator.StringMaker.Get()
            };
        }

        private static InputRequest BuildValidPodModel()
        {
            return new InputRequest()
            {
                Iban = RandomGenerator.StringMaker.Get(4) + "05700777" + RandomGenerator.StringMaker.Get(14),
                OriginalKey = RandomGenerator.StringMaker.GetNumeric(10),
                ApplicantBicCode = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

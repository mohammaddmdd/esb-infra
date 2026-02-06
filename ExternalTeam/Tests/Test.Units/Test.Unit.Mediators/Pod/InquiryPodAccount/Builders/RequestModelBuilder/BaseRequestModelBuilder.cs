using Mediator.Ex.Pod.InquiryPodAccount.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        public static InputRequest InvalidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            InvalidModel = BuildInValidModel();
        }
        public static TheoryData<InputTest> SuccessModel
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

        public static TheoryData<InputTest> NumberOfParametersExeededModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NumberOfParametersExeeded.ToSafeInt() }, InvalidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                NationalCode = RandomGenerator.StringMaker.Get(),
                RequestUUId = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get()
            };
        }

        private static InputRequest BuildInValidModel()
        {
            return new InputRequest()
            {
                NationalCode = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

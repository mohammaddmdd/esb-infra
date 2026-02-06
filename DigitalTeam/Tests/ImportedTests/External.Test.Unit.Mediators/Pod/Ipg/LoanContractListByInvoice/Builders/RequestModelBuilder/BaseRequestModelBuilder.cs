using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models;

namespace Test.Unit.Mediators.Pod.Ipg.LoanContractListByInvoice.Builders.RequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                SubjectInvoiceId = RandomGenerator.StringMaker.GetNumeric(8),
                Offset = RandomGenerator.IntegerMaker.Get(),
                Size = RandomGenerator.IntegerMaker.Get(20, 50)
            };
        }
    }
}

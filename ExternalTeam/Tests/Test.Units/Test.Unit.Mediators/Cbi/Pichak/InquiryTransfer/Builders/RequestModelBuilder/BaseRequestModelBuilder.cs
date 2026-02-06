using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        #region Properties
        public static TestInputRequest ValidModel { get; }

        public static TheoryData<InputTest> SuccessfullyTheory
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

        #endregion

        #region Constructor
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        private static TestInputRequest BuildValidModel()
        {
            return new TestInputRequest
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                ShahabId = RandomGenerator.StringMaker.Get(16),
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}

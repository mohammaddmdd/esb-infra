using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.InquiryBranchFile.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.RequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                SayadId = RandomGenerator.StringMaker.GetNumeric(15),
                IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                IdType = RandomGenerator.IntegerMaker.Get(1, 4),
                ShahabId = RandomGenerator.StringMaker.GetNumeric(16)
            };
        }
    }
}

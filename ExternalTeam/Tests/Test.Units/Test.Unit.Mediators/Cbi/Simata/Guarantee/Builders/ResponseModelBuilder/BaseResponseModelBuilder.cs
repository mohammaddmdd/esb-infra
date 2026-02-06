using Test.Unit.Mediators.Cbi.Simata.Guarantee.Models;
using Test.Unit.Mediators.Cbi.Simata.Guarantee.Models.SubTestModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessTestModel { get; }
        public static ResponseTest UnsuccessTestInvalidPromissoryCodeModel { get; }

        static BaseResponseModelBuilder()
        {
            SuccessTestModel = BuildSuccessModel();
            UnsuccessTestInvalidPromissoryCodeModel = BuildInvalidPromissoryCodeModel();
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest
            {
                ResCode = 1,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = new InfoResponseTest
                {
                    RequestId = RandomGenerator.StringMaker.GetNumeric(20),
                    UnSignedPdf = RandomGenerator.StringMaker.Get(20)
                }
            };
        }

        private static ResponseTest BuildInvalidPromissoryCodeModel()
        {
            return new ResponseTest
            {
                ResCode = -32514,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = null
            };
        }
    }
}

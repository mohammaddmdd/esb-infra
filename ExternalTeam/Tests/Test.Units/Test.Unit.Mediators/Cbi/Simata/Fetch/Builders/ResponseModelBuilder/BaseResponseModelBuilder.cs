using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.Fetch.Models;
using Test.Unit.Mediators.Cbi.Simata.Fetch.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.Fetch.Builders.ResponseModelBuilder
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
                    MultiSignedPdf = RandomGenerator.StringMaker.Get()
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

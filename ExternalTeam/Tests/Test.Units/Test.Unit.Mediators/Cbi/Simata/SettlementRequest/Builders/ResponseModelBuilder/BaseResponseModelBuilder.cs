using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Shares;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessTestModel { get; }
        public static ResponseTest UnsuccessTestModel { get; }
        public static ResponseTest UnsuccessUnknownCodeTestModel { get; }

        static BaseResponseModelBuilder()
        {
            SuccessTestModel = BuildSuccessModel();
            UnsuccessTestModel = BuildInvalidModel();
            UnsuccessUnknownCodeTestModel = BuildUnknownCodeModel();
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest
            {
                ResCode = MediatorConst.SuccessRsCode,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = new InfoTest
                {
                    RequestId = RandomGenerator.StringMaker.GetNumeric(20),
                    UnSignedPdf = RandomGenerator.StringMaker.Get(20)
                }
            };
        }

        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                ResCode = MediatorConst.UnsuccessRsCode,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = null
            };
        }
        private static ResponseTest BuildUnknownCodeModel()
        {
            return new ResponseTest
            {
                ResCode = RandomGenerator.IntegerMaker.Get(100000,999999),
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = null
            };
        }
    }
}


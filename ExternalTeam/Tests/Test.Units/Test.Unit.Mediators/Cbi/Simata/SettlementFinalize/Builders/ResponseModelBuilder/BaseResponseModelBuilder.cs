using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public ResponseTest ValidModel { get; }
        public ResponseTest InValidModel { get; }
        public ResponseTest NullMultiSignedPdfModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            InValidModel = BuildInValidModel();
            NullMultiSignedPdfModel = BuildMultiSignedPdfModel();
        }

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                ResCode = RandomGenerator.IntegerMaker.Get(1,1),
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = new Models.SubModels.InfoTest
                { 
                    MultiSignedPdf = RandomGenerator.StringMaker.Get()
                }
            };
        }

        private ResponseTest BuildInValidModel()
        {
            return new ResponseTest
            {
                ResCode = -499,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = null
            };
        }

        private ResponseTest BuildMultiSignedPdfModel()
        {
            return new ResponseTest
            {
                ResCode = RandomGenerator.IntegerMaker.Get(1, 1),
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = new Models.SubModels.InfoTest
                {
                    MultiSignedPdf = string.Empty
                }
            };
        }
    }
}

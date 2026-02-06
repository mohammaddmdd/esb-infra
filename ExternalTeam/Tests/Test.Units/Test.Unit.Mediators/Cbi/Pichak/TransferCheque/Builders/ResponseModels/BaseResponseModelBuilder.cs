using Mediator.Pichak.TransferCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.ResponseModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.ResponseModels
{
    public abstract class BaseResponseModelBuilder
    {
        public ResponseTest ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                resultCode = RandomGenerator.IntegerMaker.Get()
            };
        }
    }
}

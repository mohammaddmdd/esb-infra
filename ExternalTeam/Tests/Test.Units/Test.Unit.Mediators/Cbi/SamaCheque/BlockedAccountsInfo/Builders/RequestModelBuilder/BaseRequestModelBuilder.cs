using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.SamaCheque.BlockedAccountsInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.BlockedAccountsInfo.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {        
        public static InputRequestTest ValidModel { get; }        

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();            
        }

        public static TheoryData<InputTest> SuccessfulModel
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
        
        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                IdCheque = RandomGenerator.LongMaker.Get(),
                RequestInfo = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

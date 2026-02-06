using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        #region Properties
        public static InputRequestTest ValidModel { get; }
        #endregion

        #region Constructor
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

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

        private static InputRequestTest BuildValidModel()
        {            
            return new InputRequestTest
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                ChequeType = RandomGenerator.IntegerMaker.Get(1, 9),
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(1,9)               
            };
        }
    }
}

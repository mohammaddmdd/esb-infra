using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Builders.RequestModelBuilder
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

        public static TheoryData<InputTest> SuccessModel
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
                Trace = RandomGenerator.StringMaker.GetNumeric(8),
                Pan = RandomGenerator.StringMaker.GetNumeric(16)
            };
        }
    }
}

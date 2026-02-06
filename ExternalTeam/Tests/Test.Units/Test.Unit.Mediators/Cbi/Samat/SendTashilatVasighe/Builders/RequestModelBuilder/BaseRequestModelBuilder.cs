using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Builders.RequestModelBuilder
{
    public abstract class RequestModelBuilder
    {
        #region Properties
        public static InputRequestTest ValidModel { get; }
        #endregion

        #region Constructor
        static RequestModelBuilder()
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
                Amount = RandomGenerator.StringMaker.GetNumeric(5),
                RequestNum = RandomGenerator.StringMaker.Get(),
                Priority = RandomGenerator.StringMaker.GetNumeric(1),
                Type = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

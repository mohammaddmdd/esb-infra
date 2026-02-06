using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.RequestModels
{
    public class RequestModelBuilder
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
                bankCode = RandomGenerator.StringMaker.Get(),
                shobeCode= RandomGenerator.StringMaker.Get(),
                customer = new Customer 
                {
                    CustomerType = RandomGenerator.StringMaker.Get(),
                    NationalCd = RandomGenerator.StringMaker.Get(),
                    LegalId = RandomGenerator.StringMaker.Get(),
                    ShahabCd = RandomGenerator.StringMaker.Get(),
                    Sex = RandomGenerator.StringMaker.Get(),
                },
                exceptionFlag = RandomGenerator.StringMaker.Get(),
                maliatEstNo = RandomGenerator.StringMaker.Get(),
                orginalAmount = RandomGenerator.StringMaker.Get(),
                nerkhArz = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

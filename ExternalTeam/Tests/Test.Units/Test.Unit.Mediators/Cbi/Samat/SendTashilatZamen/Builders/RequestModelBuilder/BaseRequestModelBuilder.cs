using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatZamen.Models;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatZamen.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatZamen.Builders.RequestModelBuilder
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

            bool flag = RandomGenerator.BoolMaker.Get();

            return new InputRequestTest
            {
                BankCode = RandomGenerator.StringMaker.Get(),
                ShobeCode = RandomGenerator.StringMaker.Get(),
                Customer = new CustomerInputRequestTest
                {
                    CustomerType = RandomGenerator.StringMaker.GetNumeric(1),
                    NationalCd = flag ? RandomGenerator.StringMaker.Get() : null,
                    LegalId = !flag ? RandomGenerator.StringMaker.Get() : null,
                    ShahabCd = RandomGenerator.StringMaker.Get(),
                    Sex = RandomGenerator.StringMaker.GetNumeric(1),
                },
                RequestNum = RandomGenerator.StringMaker.Get(),
                ZmntPrcnt = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

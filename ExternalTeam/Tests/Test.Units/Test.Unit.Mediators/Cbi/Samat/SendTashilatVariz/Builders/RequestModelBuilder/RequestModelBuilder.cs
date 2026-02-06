using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        #region Properties
        public static InputRequestTest ValidModel { get; }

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

        #endregion

        #region Constructor
        static RequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                ActCode = RandomGenerator.StringMaker.GetNumeric(1),
                AmBedehiKolBnft = RandomGenerator.StringMaker.GetNumeric(7),
                AmBedehiKolOrg = RandomGenerator.StringMaker.GetNumeric(5),
                AmDirkard = RandomGenerator.StringMaker.GetNumeric(5),
                AmEltezam = RandomGenerator.StringMaker.GetNumeric(5),
                AmMashkukBnft = RandomGenerator.StringMaker.GetNumeric(5),
                AmMashkukOrg = RandomGenerator.StringMaker.GetNumeric(5),
                AmMoavaghBnft = RandomGenerator.StringMaker.GetNumeric(5),
                AmMoavaghOrg = RandomGenerator.StringMaker.GetNumeric(5),
                AmSarResidBnft = RandomGenerator.StringMaker.GetNumeric(5),
                AmSarResidOrg = RandomGenerator.StringMaker.GetNumeric(5),
                AmSukhtOrg = RandomGenerator.StringMaker.GetNumeric(5),
                BankCode = RandomGenerator.StringMaker.GetNumeric(3),
                RequestNum = RandomGenerator.StringMaker.GetNumeric(7),
                ShobeCode = RandomGenerator.StringMaker.GetNumeric(3),
                VarizDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
            };
        }
    }
}

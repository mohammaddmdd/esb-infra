using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.RequestModelBuilder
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
                RequestNum = RandomGenerator.IntegerMaker.Get(1, 3).ToString(),
                GhrDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                LastMatDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                FirstMatDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                ArzCode = RandomGenerator.IntegerMaker.Get(1,4).ToString(),
                ArzRate = RandomGenerator.IntegerMaker.Get(1, 5).ToString(),
                OriginalAm = RandomGenerator.IntegerMaker.Get(1, 6).ToString(),
                BenefitAm = RandomGenerator.IntegerMaker.Get(1, 7).ToString(),
                BenefitRate = RandomGenerator.IntegerMaker.Get(1, 8).ToString(),
                GovermentAm = RandomGenerator.IntegerMaker.Get(1, 9).ToString(),
                BankThdAm = RandomGenerator.IntegerMaker.Get(1, 7).ToString(),
                GhrType = RandomGenerator.IntegerMaker.Get(1, 6).ToString(),
                ArzTasType = RandomGenerator.IntegerMaker.Get(1, 5).ToString(),
                EstemhalType = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                EstemhalDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd")
            };
        }
    }
}

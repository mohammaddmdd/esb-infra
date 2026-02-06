using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.RequestModelBuilder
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
                BankPrcnt = RandomGenerator.IntegerMaker.Get(1, 10).ToString(),
                BoodjeBand = RandomGenerator.IntegerMaker.Get(1, 9).ToString(),
                BoodjeTbsr = RandomGenerator.IntegerMaker.Get(1, 8).ToString(),
                BoodjeYear = RandomGenerator.IntegerMaker.Get(1, 7).ToString(),
                ProgramMade = RandomGenerator.IntegerMaker.Get(1, 6).ToString(),
                ProgramNo = RandomGenerator.IntegerMaker.Get(1, 5).ToString(),
                TarhType = RandomGenerator.IntegerMaker.Get(1, 10).ToString(),
                OwnerType = RandomGenerator.IntegerMaker.Get(1, 10).ToString(),
                ConsumeLocCd = RandomGenerator.IntegerMaker.Get(1,10).ToString(),
                EconomicDtl = RandomGenerator.IntegerMaker.Get(1, 12).ToString(),
                EconomicPrt = RandomGenerator.IntegerMaker.Get(1, 20).ToString(),
                PersonCount = RandomGenerator.IntegerMaker.Get(1, 4).ToString(),
                QestCount = RandomGenerator.IntegerMaker.Get(12, 60).ToString(),
                ReceiveGole = RandomGenerator.IntegerMaker.Get(1, 18).ToString(),
                TafkikTas = RandomGenerator.IntegerMaker.Get(1, 18).ToString(),
                TasResource = RandomGenerator.IntegerMaker.Get(1, 9).ToString(),
                UseType = RandomGenerator.IntegerMaker.Get(11, 30).ToString(),
                RequestNum = RandomGenerator.StringMaker.GetNumeric(16),
            };
        }
    }
}

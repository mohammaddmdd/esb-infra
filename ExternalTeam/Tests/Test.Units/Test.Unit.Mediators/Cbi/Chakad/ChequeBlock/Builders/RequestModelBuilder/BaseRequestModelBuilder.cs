using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }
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
            return new InputRequestTest()
            {
                BlockCheque = GetBlockCheque(),
                Sign = GetSign()
            };
        }

        private static BlockChequeTest GetBlockCheque()
        {
            return new BlockChequeTest
            {
                Blocker = GetBlockerAndBlockerAgent(),
                BlockerAgent=GetBlockerAndBlockerAgent(),
                LetterDate= RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                LetterNumber=RandomGenerator.StringMaker.GetNumeric(50),
                ReasonCode=RandomGenerator.StringMaker.GetNumeric(5),
                RequestDate= RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                SayadId = RandomGenerator.StringMaker.GetNumeric(16),
               
            };
        }



        private static BlockerTest GetBlockerAndBlockerAgent()
        {
            return new BlockerTest
            {
                IdCode = ValidTestData.NationalCode,
                IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                ShahabId = ValidTestData.ShahabId
            };
        }

        private static SignTest GetSign()
        {
            return new SignTest
            {
                Cms = RandomGenerator.StringMaker.Get(),
                SigningStatus = RandomGenerator.IntegerMaker.Get(),
                SignerShahabId = ValidTestData.ShahabId,
                TokenType = RandomGenerator.IntegerMaker.Get(),
                SignerOrganizationShahabId = RandomGenerator.StringMaker.GetNumeric(16),
                LegalStamp = RandomGenerator.IntegerMaker.Get(0, 1),
                SignDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss")
            };
        }
    }
}

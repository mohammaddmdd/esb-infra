using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        protected static InputRequestTest ValidModel { get; }
        protected static InputRequestTest WithoutOptionalPropsValidModel { get; }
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

        public static TheoryData<InputTest> WithoutOptionalPropsSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, WithoutOptionalPropsValidModel.ToJson())
                };

                return theoryData;
            }
        }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            WithoutOptionalPropsValidModel = BuildWithoutOptionalPropsValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                Sign = BuildSign(),
                UnblockCheque = BuildUnBlockCheque()
            };
        }
        private static InputRequestTest BuildWithoutOptionalPropsValidModel()
        {
            return new InputRequestTest
            {
                Sign = null,
                UnblockCheque = BuildWithoutUnBlockerAgentUnBlockCheque()
            };
        }
        private static UnblockerInputRequestTest BuildUnBlocker()
        {
            return new UnblockerInputRequestTest
            {
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
                ShahabId = RandomGenerator.StringMaker.Get(16)
            };
        }
        private static UnblockerAgentInputRequestTest BuildUnBlockerAgent()
        {
            return new UnblockerAgentInputRequestTest
            {
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
                ShahabId = RandomGenerator.StringMaker.Get(16)
            };
        }
        private static SignInputRequestTest BuildSign()
        {
            return new SignInputRequestTest
            {
                Cms = RandomGenerator.StringMaker.Get(),
                LegalStamp = RandomGenerator.IntegerMaker.Get(0, 9),
                SignDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                SignerOrganizationShahabId = RandomGenerator.StringMaker.Get(16),
                SignerShahabId = RandomGenerator.StringMaker.Get(16),
                SigningStatus = RandomGenerator.IntegerMaker.Get(),
                TokenType = RandomGenerator.IntegerMaker.Get()
            };
        }
        private static UnblockChequeInputRequestTest BuildUnBlockCheque()
        {
            return new UnblockChequeInputRequestTest
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                UnblockerAgent = BuildUnBlockerAgent(),
                Unblocker = BuildUnBlocker(),
                RequestDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                LetterDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                LetterNumber = RandomGenerator.StringMaker.Get(50)
            };
        }
        private static UnblockChequeInputRequestTest BuildWithoutUnBlockerAgentUnBlockCheque()
        {
            return new UnblockChequeInputRequestTest
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                UnblockerAgent =null,
                Unblocker = BuildUnBlocker(),
                RequestDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                LetterDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                LetterNumber = RandomGenerator.StringMaker.Get(50)
            };
        }
    }
}

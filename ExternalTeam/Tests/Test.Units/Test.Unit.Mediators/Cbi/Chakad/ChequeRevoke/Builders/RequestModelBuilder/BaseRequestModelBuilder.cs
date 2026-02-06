using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Builders.RequestModelBuilder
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
                RevokeCheque = RevokeChequeBuilder(),
                Sign = SignBuilder()
            };
        }

        private static RevokerChequeTest RevokeChequeBuilder()
        {
            return new RevokerChequeTest()
            {
                SayadId = RandomGenerator.StringMaker.GetNumeric(16),
                Revoker = RevokerBuilder(),
                RevokerAgent= RevokerAgentBuilder(),
                RevokeDate= RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss")
            };
        }

        private static RevokerTest RevokerBuilder()
        { 
            return new RevokerTest
            {
                IdCode = ValidTestData.NationalCode,
                IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                ShahabId = ValidTestData.ShahabId
            };
        }

        private static RevokerAgentTest RevokerAgentBuilder()
        {
            return new RevokerAgentTest
            {
                IdCode = ValidTestData.NationalCode,
                IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                ShahabId = ValidTestData.ShahabId
            };
        }
                       
        private static SignTest SignBuilder()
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

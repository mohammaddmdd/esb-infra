using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidSaftehModel { get; }
        public static SsoInputRequestTest ValidSsoSuccessModel { get; }
        public static SsoInputRequestTest ValidSsoFailedModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidSaftehModel = BuildValidSaftehModel();
            ValidSsoSuccessModel = BuildValidSsoSuccessModel();
            ValidSsoFailedModel = BuildValidSsoFailedModel();
        }

        private static InputRequestTest BuildValidSaftehModel()
        {
            return new InputRequestTest
            {
                RequestId = RandomGenerator.StringMaker.Get(),
                ClientInfo = RandomGenerator.StringMaker.Get()
            };
        }

        private static SsoInputRequestTest BuildValidSsoSuccessModel()
        {
            return new SsoInputRequestTest
            {
                IsSuccess = true,
                RsCode = 1,
                Message = RandomGenerator.StringMaker.Get(),
                ErrorList = null,
                ResultData = new ResultDataTest
                {
                    Guid = RandomGenerator.StringMaker.GetGuid(),
                    RequestId = RandomGenerator.StringMaker.Get(),
                    SignedData = RandomGenerator.StringMaker.Get(),
                }
            };
        }

        private static SsoInputRequestTest BuildValidSsoFailedModel()
        {
            return new SsoInputRequestTest
            {
                IsSuccess = false,
                RsCode = RandomGenerator.IntegerMaker.Get(4, 4),
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = new ResultDataTest
                { 
                    Guid= RandomGenerator.StringMaker.GetGuid(),
                    RequestId= RandomGenerator.StringMaker.Get(),
                    SignedData= RandomGenerator.StringMaker.Get(),
                }
            };
        }
    }
}

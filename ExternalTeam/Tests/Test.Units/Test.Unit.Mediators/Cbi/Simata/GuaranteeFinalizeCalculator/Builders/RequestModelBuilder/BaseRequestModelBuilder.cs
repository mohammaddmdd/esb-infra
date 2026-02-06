using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeCalculator.Models;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeCalculator.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static SaftehInputRequestTest ValidSaftehModel { get; }
        public static SsoInputRequestTest ValidSsoSuccessModel { get; }
        public static SsoInputRequestTest ValidSsoFailedModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidSaftehModel = BuildValidSaftehModel();
            ValidSsoSuccessModel = BuildValidSsoSuccessModel();
            ValidSsoFailedModel = BuildValidSsoFailedModel();
        }       

        private static SaftehInputRequestTest BuildValidSaftehModel()
        {
            return new SaftehInputRequestTest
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
                ResultData = new ResultDataModelTest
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
                ResultData = null
            };
        }
    }
}

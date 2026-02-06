using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepareResult.Models;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepareResult.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResult()
        {
            return new ResponseTest
            {
                IsSuccess = true,
                ResultData = new Models.SubModels.ResultDataTest
                {
                    CellPhoneNumber = RandomGenerator.StringMaker.GetNumeric(11)
                }
            };
        }
    }
}

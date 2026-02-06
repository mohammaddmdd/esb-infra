using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public InputTest InvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildInvalidDataResponse()
                };
            }
        }

        public InputTest ValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidDataResponse()
        {
            return new ResponseModelTest
            {
                ServiceRsCode = 144,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get()
            }.ToJson();
        }

        private static string BuildValidModel()
        {
            return new ResponseModelTest
            {
                CardAccountStateType = RandomGenerator.StringMaker.GetNumeric(4),
                CardAccountStateTitle = RandomGenerator.StringMaker.Get(),
                CardAccountNextState = RandomGenerator.StringMaker.GetNumeric(4),
                CardAccountNextStateTitle = RandomGenerator.StringMaker.Get(),
                ServiceRsCode = 1,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get()
            }.ToJson();
        }
        #endregion
    }
}

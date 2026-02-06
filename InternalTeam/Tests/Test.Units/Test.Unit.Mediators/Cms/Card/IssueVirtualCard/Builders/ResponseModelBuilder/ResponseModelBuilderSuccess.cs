using Mediator.In.Cms.IssueVirtualCard.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public static InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel().ToJson()
                };
            }
        }
        #region PrivateMethods
        public static ResponseModel BuildValidModel()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 1,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                CardPAN = RandomGenerator.StringMaker.Get(),
                ExpireDate = RandomGenerator.StringMaker.Get(),
            };
        }
        #endregion
    }
}

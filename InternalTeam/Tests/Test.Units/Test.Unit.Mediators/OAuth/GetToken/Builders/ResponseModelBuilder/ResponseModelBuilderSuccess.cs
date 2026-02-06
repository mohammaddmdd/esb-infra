using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.OAuth.GetToken.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }
        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"{{
        ""access_token"": ""{RandomGenerator.StringMaker.Get()}"",
        ""token_type"": ""{RandomGenerator.StringMaker.Get()}"",
        ""expires_in"": {RandomGenerator.IntegerMaker.Get()},
        ""scope"":""{RandomGenerator.StringMaker.Get()}"",
        ""iat"":""{RandomGenerator.IntegerMaker.Get()}""}}";

        }
        #endregion
    }
}

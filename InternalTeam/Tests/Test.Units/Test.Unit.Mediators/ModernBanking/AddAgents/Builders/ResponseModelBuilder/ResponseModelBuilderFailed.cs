using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.AddAgents.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public InputTest OutFlowInvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = string.Empty
                };
            }
        }

        public InputTest OutFlowInvalidToken
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.AuthenticationError.ToInt() },
                    RequestBody = string.Empty
                };
            }
        }

        public InputTest OutFlowBadRequest
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.InvalidValueFormat.ToInt(), RsCodeResource.WrongInputParameters.ToInt() },
                    RequestBody = BuildBadRequestResponse()
                };
            }
        }

        #region PrivateMethods
        private static string BuildBadRequestResponse()
        {
            return $@"
{{
    ""type"": ""{RandomGenerator.StringMaker.Get()}"",
    ""title"": ""{RandomGenerator.StringMaker.Get()}"",
    ""status"": {RandomGenerator.IntegerMaker.Get()},
    ""errors"": {{
        ""AgentNationalCodes[0]"": [
            ""{RandomGenerator.StringMaker.Get()}"",
            ""{RandomGenerator.StringMaker.Get()}"",
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }}
}}";
        }
        #endregion
    }
}

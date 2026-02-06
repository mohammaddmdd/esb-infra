using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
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
        private static string BuildValidModel()
        {
            return $@"{{
    ""designs"": {{
        ""results"": [
   {{
        ""definitionId"": {RandomGenerator.IntegerMaker.Get()},
        ""title"": ""{RandomGenerator.StringMaker.Get()}"",
        ""firstStateName"": ""{RandomGenerator.StringMaker.Get()}"",
        ""data"": {{
          ""depositNumber"": ""{RandomGenerator.StringMaker.Get()}""
        }},
        ""designer"": ""{RandomGenerator.StringMaker.Get()}"",
        ""starters"": [
          ""{RandomGenerator.StringMaker.Get()}""
        ],
        ""userStates"": [
          {{
            ""assignees"": [
              ""{RandomGenerator.StringMaker.Get()}""
            ],
            ""name"": ""{RandomGenerator.StringMaker.Get()}"",
            ""location"": {{
              ""x"": {RandomGenerator.IntegerMaker.Get()},
              ""y"": {RandomGenerator.IntegerMaker.Get()}
            }}
          }}
        ],
        ""endSuccessStates"": [
          {{
            ""name"": ""{RandomGenerator.StringMaker.Get()}"",
            ""location"": {{
              ""x"": {RandomGenerator.IntegerMaker.Get()},
              ""y"": {RandomGenerator.IntegerMaker.Get()}
            }}
          }}
        ],
        ""endFailedStates"": [],
        ""userTransitions"": [
          {{
            ""name"": ""{RandomGenerator.StringMaker.Get()}"",
            ""sourceStateName"": ""{RandomGenerator.StringMaker.Get()}"",
            ""destinationStateName"": ""{RandomGenerator.StringMaker.Get()}"",
            ""submitButtonText"": ""{RandomGenerator.StringMaker.Get()}"",
            ""submitButtonType"": {RandomGenerator.IntegerMaker.Get()},
            ""transitionInputCollection"": {{
              ""textInputs"": [],
              ""checkboxInputs"": []
            }},
            ""points"": [
              {{
                ""x"": {RandomGenerator.IntegerMaker.Get()},
                ""y"": {RandomGenerator.IntegerMaker.Get()}
              }}
            ]
          }}
        ],
        ""id"": {RandomGenerator.IntegerMaker.Get()},
        ""creationTimestamp"": ""{RandomGenerator.StringMaker.GetTimeNow()}"",
        ""isEnable"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()}
      }}
],
        ""pageSize"": {RandomGenerator.IntegerMaker.Get()},
        ""pageNumber"": {RandomGenerator.IntegerMaker.Get()},
        ""total"": {RandomGenerator.IntegerMaker.Get()}
    }}
}}";
        }
        #endregion
    }
}
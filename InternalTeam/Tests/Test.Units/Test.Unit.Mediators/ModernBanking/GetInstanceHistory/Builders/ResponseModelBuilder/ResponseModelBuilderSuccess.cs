using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.GetInstanceHistory.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidDataWithCancelationDetail
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModelWithCancelationDetail()
                };
            }
        }
        public InputTest OutFlowValidDataWithoutCancelationDetail
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModelWithoutCancelationDetail()
                };
            }
        }
        #region PrivateMethods
        private static string BuildValidModelWithCancelationDetail()
        {
            return $@"{{
  ""transitions"": [
    {{
      ""transitionId"": {RandomGenerator.IntegerMaker.Get()},
      ""timestamp"": ""2022-11-03T07:19:39.7632787+00:00"",
      ""actorUserId"": ""{RandomGenerator.StringMaker.Get()}"",
      ""data"": {{
        ""isSigned"": ""{RandomGenerator.BoolMaker.Get()}""
      }}
    }}
  ],
  ""cancelationDetail"": {{
    ""timestamp"": ""2022-11-03T11:19:16.0355871+03:30"",
    ""actorUserId"": ""{RandomGenerator.StringMaker.Get()}""
  }}
}}";
        }
        private static string BuildValidModelWithoutCancelationDetail()
        {
            return $@"{{
  ""transitions"": [
    {{
      ""transitionId"": {RandomGenerator.IntegerMaker.Get()},
      ""timestamp"": ""2022-11-03T07:19:39.7632787+00:00"",
      ""actorUserId"": ""{RandomGenerator.StringMaker.Get()}"",
      ""data"": {{
        ""isSigned"": ""{RandomGenerator.BoolMaker.Get()}""
      }}
    }}
  ],
  ""cancelationDetail"": null
}}";
            #endregion
        }
    }
}
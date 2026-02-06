using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.GetMyInstances.Builders.ResponseModelBuilder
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
  ""instances"": {{
    ""results"": [
           {{
        ""id"": {RandomGenerator.IntegerMaker.Get()},
        ""workflowDesignId"": {RandomGenerator.IntegerMaker.Get()},
        ""starter"":""{RandomGenerator.StringMaker.GetNumeric(4)}"",
        ""currentStateName"":  ""{RandomGenerator.StringMaker.Get()}"",
        ""status"": {RandomGenerator.IntegerMaker.Get()},
        ""startTimestamp"": ""2022-11-03T06:15:28.7664673+00:00"",
        ""data"": {{
          ""sourceDeposit"": ""{RandomGenerator.StringMaker.Get()}"",
          ""destinationDeposit"": ""{RandomGenerator.StringMaker.Get()}"",
          ""amount"":{RandomGenerator.IntegerMaker.Get()},
          ""sourceComment"":  ""{RandomGenerator.StringMaker.Get()}"",
          ""destinationComment"":  ""{RandomGenerator.StringMaker.Get()}"",
          ""paymentId"":  ""{RandomGenerator.StringMaker.Get()}""
        }},
        ""rowVersion"":  ""{RandomGenerator.StringMaker.Get()}""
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
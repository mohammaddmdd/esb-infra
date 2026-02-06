using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.GetSingleInstance.Builders.ResponseModelBuilder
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
  ""instance"": {{
    ""id"": {RandomGenerator.IntegerMaker.Get()},
    ""workflowDesignId"": {RandomGenerator.IntegerMaker.Get()},
    ""starter"": ""{RandomGenerator.IntegerMaker.Get()}"",
    ""currentStateName"": ""{RandomGenerator.StringMaker.Get()}"",
    ""status"": {RandomGenerator.IntegerMaker.Get(1,10)},
    ""startTimestamp"": ""2022-11-03T06:15:28.7664673+00:00"",
    ""data"": {{
      ""sourceDeposit"": ""{RandomGenerator.StringMaker.Get()}"",
      ""destinationDeposit"": ""{RandomGenerator.StringMaker.Get()}"",
      ""amount"": ""{RandomGenerator.StringMaker.Get()}"",
      ""sourceComment"": ""{RandomGenerator.StringMaker.Get()}"",
      ""destinationComment"": ""{RandomGenerator.StringMaker.Get()}"",
      ""paymentId"": null
    }},
    ""rowVersion"": ""{RandomGenerator.StringMaker.Get()}""
  }}
}}";
        }
        #endregion
    }
}
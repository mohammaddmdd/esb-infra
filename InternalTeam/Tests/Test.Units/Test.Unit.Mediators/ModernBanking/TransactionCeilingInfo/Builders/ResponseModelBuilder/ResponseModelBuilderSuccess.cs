using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Builders.ResponseModelBuilder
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
            return $@"[
    {{
        ""action"": {RandomGenerator.IntegerMaker.Get()},
        ""sourceTransfer"":
        {{
            ""type"": {RandomGenerator.IntegerMaker.Get()},
            ""value"": null
        }},
        ""destTransfer"":
        {{
            ""type"": {RandomGenerator.IntegerMaker.Get()},
            ""value"": null
        }},
        ""currency"": {RandomGenerator.IntegerMaker.Get()},
        ""periodType"": {RandomGenerator.IntegerMaker.Get()},
        ""allowableAmount"": {RandomGenerator.DecimalMaker.Get()},
        ""sumAmount"": {RandomGenerator.IntegerMaker.Get()},
        ""remainAmount"": {RandomGenerator.DecimalMaker.Get()}
    }},
    {{
        ""action"": {RandomGenerator.IntegerMaker.Get()},
        ""sourceTransfer"":
        {{
            ""type"": {RandomGenerator.IntegerMaker.Get()},
            ""value"": ""{RandomGenerator.StringMaker.Get()}""
        }},
        ""destTransfer"":
        {{
            ""type"": {RandomGenerator.IntegerMaker.Get()},
            ""value"": null
        }},
        ""currency"": {RandomGenerator.IntegerMaker.Get()},
        ""periodType"": {RandomGenerator.IntegerMaker.Get()},
        ""allowableAmount"": {RandomGenerator.DecimalMaker.Get()},
        ""sumAmount"": {RandomGenerator.IntegerMaker.Get()},
        ""remainAmount"": {RandomGenerator.DecimalMaker.Get()}
    }}
]";
        }
        #endregion
    }
}
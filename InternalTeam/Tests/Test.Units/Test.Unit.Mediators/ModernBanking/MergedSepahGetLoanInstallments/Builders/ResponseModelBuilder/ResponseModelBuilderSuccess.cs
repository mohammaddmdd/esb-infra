using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.MergedSepahGetLoanInstallments.Builders.ResponseModelBuilder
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
            return $@"
{{
    ""bankExclusiveStatusCode"": null,
    ""bankExclusiveStatusName"": null,
    ""transactionDate"": ""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
    ""results"": [
        {{
            ""dueDate"": ""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
            ""installmentAmount"": {RandomGenerator.IntegerMaker.Get()},
            ""installmentRatioFromOrigin"": {RandomGenerator.IntegerMaker.Get()},
            ""installmentRatioFromCommission"": {RandomGenerator.IntegerMaker.Get()},
            ""delay"": {RandomGenerator.IntegerMaker.Get()},
            ""paidAmount"": {RandomGenerator.IntegerMaker.Get()},
            ""paymentDate"": ""{RandomGenerator.DateTimeMaker.GetMiladi()}""
        }}
    ]
}}";
        }
        #endregion
    }
}

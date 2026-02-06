using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.OAuth.GetToken.Builders.ResponseModelBuilder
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
                    RequestBody = BuildInvalidDataResponse()
                };
            }
        }

        public InputTest OutFlowRecordNotFound
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                    RequestBody = BuildEmptyResultsResponse()
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidDataResponse()
        {
            return $@"
{{
    ""error"": ""{RandomGenerator.StringMaker.Get()}"",
    ""error_description"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }

        private static string BuildEmptyResultsResponse()
        {
            return $@"
{{
    ""bankExclusiveStatusCode"": null,
    ""bankExclusiveStatusName"": null,
    ""transactionDate"": ""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
    ""results"": [
    ]
}}";
        }
        #endregion
    }
}

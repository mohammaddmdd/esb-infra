using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Builders.ResponseModelBuilder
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

        public InputTest OutFlowInvalidToken
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.AuthenticationError.ToInt() },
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

        public InputTest OutFlowInvalidValueFormat
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.InvalidValueFormat.ToInt() },
                    RequestBody = BuildInvalidValueFormatDataResponse()
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidDataResponse()
        {
            return $@"
{{
    ""code"": ""{RandomGenerator.StringMaker.GetNumeric(5)}"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }

        private static string BuildEmptyResultsResponse()
        {
            return $@"[]";
        }

        private static string BuildInvalidValueFormatDataResponse()
        {
            return $@"
{{
    ""validations"": {{
        ""input.TrxType"": [
            ""The value '1.2' is not valid for TrxType.""
        ],
        ""input.TransferType"": []
    }},
    ""code"": ""VALIDATION_ERROR"",
    ""message"": ""The request is invalid.""
}}";
        }
        #endregion
    }
}

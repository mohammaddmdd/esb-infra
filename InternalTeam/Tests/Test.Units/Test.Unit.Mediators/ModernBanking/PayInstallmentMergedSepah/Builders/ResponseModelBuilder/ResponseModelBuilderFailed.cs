using System;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public InputTest OutFlowInvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.AccessDenied.ToInt() },
                    RequestBody = BuildInvalidDataResponse()
                };
            }
        }
        public InputTest OutFlowUnauthorizedResponse
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.AuthenticationError.ToInt() },
                    RequestBody = BuildUnauthorizedResponse()
                };
            }
        }
        public InputTest OutFlowDeactiveResponse
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.InternalError.ToInt() },
                    RequestBody = BuildDeactiveResponse()
                };
            }
        }
        public InputTest OutFlowValidationErrorResponse
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.InvalidValueFormat.ToInt() },
                    RequestBody = BuildValidationErrorResponse()
                };
            }
        }
        #region PrivateMethods
        public static string BuildValidationErrorResponse()
        {
            return $@"
{{
    ""validations"": {{
        ""input.Amount"": [
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }},
    ""code"": ""VALIDATION_ERROR"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }
        public static string BuildInvalidDataResponse()
        {
            return $@"
{{
    ""code"": ""5004"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }
        public static string BuildUnauthorizedResponse()
        {
            return $@"
{{""code"": ""Unauthorized"",""message"": ""{RandomGenerator.StringMaker.Get()}""}}";
        }
        public static string BuildDeactiveResponse()
        {
            return $@"
{{""code"": ""0"",""message"": ""{RandomGenerator.StringMaker.Get()}""}}";
        }
        #endregion
    }

}

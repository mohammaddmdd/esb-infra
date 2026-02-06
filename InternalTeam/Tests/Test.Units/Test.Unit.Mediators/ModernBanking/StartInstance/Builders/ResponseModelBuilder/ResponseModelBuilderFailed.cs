using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.StartInstance.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        
        public static TheoryData<InputTest> OutFlowBadRequestWithBusinessValidationError
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.InvalidValueFormat.ToInt() },
                    RequestBody = BuildBadRequestWithBusinessValidationError()
                    }
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> OutFlowBadRequest
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildInvalidDataResponse()
                    }
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> OutFlowInvalidToken
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.AuthenticationError.ToInt() },
                         RequestBody = BuildInvalidDataResponse()
                    }
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> OutFlowInternalServerError
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                         RequestBody = BuildInvalidDataResponse()
                    }
                };
                return theoryData;
            }
        }


        #region PrivateMethods
        private static string BuildInvalidDataResponse()
        {
            return $@"{{
    ""code"": ""{RandomGenerator.StringMaker.Get()}"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }
        private static string BuildBadRequestWithBusinessValidationError()
        {
            return $@"{{
    ""validations"": {{
        ""amount"": [
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }},
    ""code"": ""VALIDATION_ERROR"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }

        #endregion
    }
}

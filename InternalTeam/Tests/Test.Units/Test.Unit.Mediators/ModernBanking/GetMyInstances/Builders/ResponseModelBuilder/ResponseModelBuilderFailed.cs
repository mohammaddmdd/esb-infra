using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetMyInstances.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowBadRequest
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.InvalidValueFormat.ToInt() },
                    RequestBody = BuildBadRequest()
                    }
                };
                return theoryData;
            }
        }
        public static TheoryData<InputTest> OutFlowBadRequestWithoutErrorValidation
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildBadRequestWithoutErrorValidation()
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
        private static string BuildBadRequest()
        {
            return $@"{{
    ""validations"": {{
        ""input.Id"": [
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }},
    ""code"": ""VALIDATION_ERROR"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }
        private static string BuildBadRequestWithoutErrorValidation()
        {
            return $@"{{
    ""validations"": {{
        ""input.Id"": [
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }},
    ""code"": ""{RandomGenerator.StringMaker.Get()}"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }
        #endregion
    }
}

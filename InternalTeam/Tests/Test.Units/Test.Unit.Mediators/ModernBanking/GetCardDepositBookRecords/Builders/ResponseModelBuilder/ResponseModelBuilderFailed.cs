using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;


namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildEmptySubsystem()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidDataResponse()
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
                         RsCode = new[] { RsCodeResource.InvalidValueFormat.ToInt() },
                    RequestBody = BuildBadRequestResponse()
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

        public static TheoryData<InputTest> OutFlowEmptyList
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                         RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                         RequestBody = BuildEmptyList()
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

        private static string BuildEmptySubsystem()
        {
            return $@"{{
    ""validations"": {{
        ""subsystem"": [],
        ""subsystem.Int32"": [
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }},
    ""code"": ""{RandomGenerator.StringMaker.Get()}"",
    ""message"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }

        private static string BuildEmptyList()
        {
            return $@"[ ]";
        }

        private static string BuildBadRequestResponse()
        {
            return $@"
{{
    ""type"": ""{RandomGenerator.StringMaker.Get()}"",
    ""title"": ""{RandomGenerator.StringMaker.Get()}"",
    ""status"": {RandomGenerator.IntegerMaker.Get()},
    ""errors"": {{
        ""AgentNationalCodes[0]"": [
            ""{RandomGenerator.StringMaker.Get()}"",
            ""{RandomGenerator.StringMaker.Get()}"",
            ""{RandomGenerator.StringMaker.Get()}""
        ]
    }}
}}";
        }

        #endregion
    }
}


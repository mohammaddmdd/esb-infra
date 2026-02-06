using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SSO.InquiryDigitalSignature.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public static TheoryData<InputTest> OutFlowValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                        RequestBody = BuildValidModel()
                    },
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                        RequestBody = BuildValidModelWithoutSignature()
                    }
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"
{{
    ""UserIdentifier"": {{}},
    ""MSSP_TransID"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
    ""Status"":
    {{
        ""StatusCode"":
        {{
            ""Value"": {RandomGenerator.IntegerMaker.Get()}
        }},
        ""StatusMessage"": ""{RandomGenerator.StringMaker.Get()}"",
        ""StatusDetail"": ""{RandomGenerator.StringMaker.Get()}""
    }},
    ""Signature"": ""{RandomGenerator.StringMaker.Get()}""
}}";
        }

        private static string BuildValidModelWithoutSignature()
        {
            return $@"
{{
    ""UserIdentifier"":
    {{
        ""owner"": ""{RandomGenerator.StringMaker.Get()}"",
        ""holder"": ""{RandomGenerator.StringMaker.Get()}"",
        ""certificateProfileTypeId"": {RandomGenerator.IntegerMaker.Get()},
        ""certificateAlias"": ""{RandomGenerator.StringMaker.Get()}""
    }},
    ""Status"":
    {{
        ""StatusCode"":
        {{
            ""Value"": {RandomGenerator.IntegerMaker.Get()}
        }},
        ""StatusMessage"": ""{RandomGenerator.StringMaker.Get()}"",
        ""StatusDetail"": ""{RandomGenerator.StringMaker.Get()}""
    }}
}}";
        }
        #endregion
    }
}

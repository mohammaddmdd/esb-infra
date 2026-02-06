using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SSO.DigitalSignatureRequest.Builders.ResponseModelBuilder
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
                        RequestBody = BuildInvalidParameters()
                    } 
                };
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidParameters()
        {
            return $@"{{""error_message"":{{
            ""time"": ""{RandomGenerator.StringMaker.Get()}"",
            ""message"": ""{RandomGenerator.StringMaker.Get()}"",
            ""rs_code"": ""{RandomGenerator.StringMaker.GetNumeric(5)}""}}}}";
        }
        
        #endregion
    }
}


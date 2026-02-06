using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.SSO.DigitalSignatureRequest.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }
        #region PrivateMethods
    //    private string BuildValidModel()
    //    {
    //        return $@"{{
    //    ""UserIdentifier"": {{
    //    ""owner"": ""{RandomGenerator.StringMaker.Get()}"",
    //    ""holder"": ""{RandomGenerator.StringMaker.Get()}"",
    //    ""certificateProfileTypeId"": {RandomGenerator.IntegerMaker.Get()},
    //    ""certificateAlias"": ""{RandomGenerator.StringMaker.Get()}""
    //}},
    //""MSSP_TransID"": ""{RandomGenerator.IntegerMaker.Get()}"",
    //""Status"": {{
    //            ""StatusCode"": {{
    //                ""Value"": {RandomGenerator.IntegerMaker.Get()}
    //            }},
    //    ""StatusMessage"": ""{RandomGenerator.StringMaker.Get()}"",
    //    ""StatusDetail"": ""{RandomGenerator.StringMaker.Get()}""
    //}}
    //}} ";
    //   }

        private string BuildValidModel()
        {
            return $@"{{
        ""UserIdentifier"": {{
        ""owner"": ""{RandomGenerator.StringMaker.Get()}"",
        ""holder"": ""{RandomGenerator.StringMaker.Get()}"",
        ""certificateProfileTypeId"": {RandomGenerator.IntegerMaker.Get()},
        ""certificateAlias"": ""{RandomGenerator.StringMaker.Get()}""
    }},
    ""MSSP_TransID"":""{RandomGenerator.StringMaker.GetNumeric(10)}"",
    ""Status"": {{
                ""StatusCode"": {{
                    ""Value"":{RandomGenerator.IntegerMaker.Get()}
                }},
        ""StatusMessage"": ""{RandomGenerator.StringMaker.Get()}"",
        ""StatusDetail"": ""{RandomGenerator.StringMaker.Get()}""
    }},
    ""Signature"":""{RandomGenerator.StringMaker.Get()}""}}";

        }
        #endregion
    }
}

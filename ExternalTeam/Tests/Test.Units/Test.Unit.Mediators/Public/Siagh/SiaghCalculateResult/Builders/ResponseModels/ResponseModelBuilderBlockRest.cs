using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Public.Siagh.SiaghCalculateResult.Builders.ResponseModels
{
    public class ResponseModelBuilderBlockRestSuccess
    {
        public InputTest InFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel(),
                    ExtraData = new object[] { BuildValidBlockModelRest() }
                };
            }
        }

        private string BuildValidModel()
        {
            return string.Empty;
        }

        //{"ErrorCode":5,"ErrorMessage":"مشخصات کلیدی تکراری میباشد."}


        private static string BuildValidBlockModelRest()
        {
            return $@"{{
                            ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""Organization"":""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                            ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                            ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()},
                            ""BlockAmount"": {RandomGenerator.IntegerMaker.Get()}
                      }}";
        }
    }

    public class ResponseModelBuilderBlockRestFailed
    {
        public InputTest InFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel(),
                    ExtraData = new object[] { BuildValidBlockModelRest() }
                };
            }
        }

        private string BuildValidModel()
        {
            return @"{""ErrorCode"":5,""ErrorMessage"":""مشخصات کلیدی تکراری میباشد.""}";
        }

        private static string BuildValidBlockModelRest()
        {
            return $@"{{
                            ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""Organization"":""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                            ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                            ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()},
                            ""BlockAmount"": {RandomGenerator.IntegerMaker.Get()}
                      }}";
        }
    }
}

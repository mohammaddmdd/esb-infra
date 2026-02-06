using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Public.Siagh.SiaghCalculateResult.Builders.ResponseModels
{
    public class ResponseModelBuilderInquirySoapSuccess
    {
        public InputTest InFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel(),
                    ExtraData = new object[] { BuildValidInquiryModelRest() }
                };
            }
        }

        private string BuildValidModel()
        {
            return @"{""TotalBalance"":564545.0,""AvailableBalance"":564343.0,""AccountStatus"":1,""Persons"":[{ ""PersonType"":1,""PersonCode"":""0293393133"",""FirstName"":""محمد"",""LastName"":""رحمانيان"",""OwnerPercent"":100}]}";
        }

        private static string BuildValidInquiryModelRest()
        {
            return $@"{{
                          ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",                      
                          ""Organization"":""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                          ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                          ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                          ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                          ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()}
                      }}";
        }
    }

    public class ResponseModelBuilderInquirySoapFailed
    {
        public InputTest InFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel(),
                    ExtraData = new object[] { BuildValidInquiryModelRest() }
                };
            }
        }

        private string BuildValidModel()
        {
            return @"<SignedInput>{""ErrorCode"":7,""ErrorMessage"":""شماره حساب با صاحب حساب تطابق ندارد""}</SignedInput>";
        }


        private static string BuildValidInquiryModelRest()
        {
            return $@"{{
                          ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",                      
                          ""Organization"":""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                          ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                          ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                          ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                          ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()}
                      }}";
        }
    }
}

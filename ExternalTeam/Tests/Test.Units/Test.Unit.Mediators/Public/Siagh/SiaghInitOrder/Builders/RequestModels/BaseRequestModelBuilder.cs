using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Public.Siagh.SiaghInitOrder.Builders.RequestModels
{
    public abstract class BaseRequestModelBuilder
    {
        public static string ValidInquiryModelRest { get; }
        public static string ValidInquiryModelSoap { get; }
        public static string ValidBlockModelRest { get; }
        public static string ValidBlockModelSoap { get; }
        public static string ValidUnBlockModelRest { get; }
        public static string ValidUnBlockModelSoap { get; }

        static BaseRequestModelBuilder()
        {
            ValidInquiryModelRest = BuildValidInquiryModelRest();
            ValidInquiryModelSoap = BuildValidInquiryModelSoap();
            ValidBlockModelRest = BuildValidBlockModelRest();
            ValidBlockModelSoap = BuildValidBlockModelSoap();
            ValidUnBlockModelRest = BuildValidUnBlockModelRest();
            ValidUnBlockModelSoap = BuildValidUnBlockModelSoap();
        }

        public static TheoryData<InputTest> SuccessInquiryModelRest
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidInquiryModelRest)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessInquiryModelSoap
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidInquiryModelSoap)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessBlockModelRest
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidBlockModelRest)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessBlockModelSoap
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidBlockModelSoap)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessUnBlockModelRest
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidUnBlockModelRest)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessUnBlockModelSoap
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidUnBlockModelSoap)
                };

                return theoryData;
            }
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

        private static string BuildValidInquiryModelSoap()
        {
            return $@"<SignedInput>{{
                          ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",                      
                          ""Organization"":""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                          ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                          ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                          ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                          ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()}
                      }}</SignedInput>";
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

        private static string BuildValidBlockModelSoap()
        {
            return $@"<SignedInput>{{
                            ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""Organization"":""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                            ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                            ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()},
                            ""BlockAmount"": {RandomGenerator.IntegerMaker.Get()}
                      }}</SignedInput>";
        }

        private static string BuildValidUnBlockModelRest()
        {
            return $@"{{
                            ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""BlockLetterNumber"":""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""Organization"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                            ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                            ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()}
                      }}";
        }

        private static string BuildValidUnBlockModelSoap()
        {
            return $@"<SignedInput>{{
                            ""LetterNumber"": ""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""BlockLetterNumber"":""{RandomGenerator.StringMaker.GetNumeric(17)}"",
                            ""Organization"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""AccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(24)}"",
                            ""PersonType"": ""{RandomGenerator.StringMaker.GetNumeric(1)}"",
                            ""PersonCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                            ""IsReal"": {RandomGenerator.BoolMaker.Get().ToString().ToLower()}
                      }}</SignedInput>";
        }
    }
}

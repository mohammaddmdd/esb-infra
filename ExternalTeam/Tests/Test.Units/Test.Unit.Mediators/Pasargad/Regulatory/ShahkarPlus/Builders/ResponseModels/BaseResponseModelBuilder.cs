using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pasargad.Regulatory.ShahkarPlus.Builders.ResponseModels
{
    public abstract class BaseResponseModelBuilder
    {
        public static string Success { get; }
        public static string Failed { get; }

        static BaseResponseModelBuilder()
        {
            Success = BuildSuccessResponse();
            Failed = BuildFailedResponse();
        }

        public static TheoryData<InputTest> SuccessResponse
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, Success)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedResponse
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, Failed)
                };

                return theoryData;
            }
        }

        private static string BuildSuccessResponse()
        {
            return $@"{{
                        ""response"": 200,
                        ""requestId"": ""{RandomGenerator.LongMaker.Get()}"",
                        ""id"": null,
                        ""result"": ""OK."",
                        ""comment"": ""{RandomGenerator.StringMaker.Get()}""
                    }}";
        }

        private static string BuildFailedResponse()
        {
            return $@"{{
                        ""response"": 311,
                        ""requestId"": ""{RandomGenerator.LongMaker.Get()}"",
                        ""id"": null,
                        ""result"": ""InvalidField:identificationNo;"",
                        ""comment"": ""{RandomGenerator.StringMaker.Get()}""
                     }}";
        }
    }
}

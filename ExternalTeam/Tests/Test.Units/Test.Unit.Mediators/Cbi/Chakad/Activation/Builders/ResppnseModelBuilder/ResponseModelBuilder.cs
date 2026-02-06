using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Models;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Builders.ResppnseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static FailedValidationResponseTest FailedValidation { get; }
        public static FailedResponseTest FailedResponse { get; }

        static ResponseModelBuilder()
        {
            FailedValidation = BuildFailedValidationModel();
            FailedResponse = BuildFailedModel();
        }

        public static TheoryData<InputTest> FailedValidationModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },FailedValidation.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.TicketNumberIsIncorrect.ToSafeInt() },FailedResponse.ToJson())
                };

                return theoryData;
            }
        }

        private static FailedValidationResponseTest BuildFailedValidationModel()
        {
            return new FailedValidationResponseTest()
            {
                ErrorCode = ActivationTestConst.Sys101,
                ErrorMessage = new Dictionary<string, string>()
                {
                   { $"{RandomGenerator.StringMaker.Get()}[0].{RandomGenerator.StringMaker.Get()}", RandomGenerator.StringMaker.Get() }
                }
            };
        }

        private static FailedResponseTest BuildFailedModel()
        {
            return new FailedResponseTest()
            {
                ErrorCode = ActivationTestConst.CSR110,
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.ResppnseModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.RequestPersonNotAvailable.ToSafeInt() },FailedResponse.ToJson())
                };

                return theoryData;
            }
        }

        private static FailedValidationResponseTest BuildFailedValidationModel()
        {
            return new FailedValidationResponseTest()
            {
                ErrorCode = ChequeUnBlockTestConsts.DatabaseSystemError,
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
                ErrorCode = ChequeUnBlockTestConsts.BlockerIsNotInTheTransmissionChain,
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

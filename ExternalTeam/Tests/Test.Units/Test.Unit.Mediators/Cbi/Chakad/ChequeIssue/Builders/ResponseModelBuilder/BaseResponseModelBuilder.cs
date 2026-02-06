using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeIssue.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssue.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        private static FailedResponse FailedResponseModel { get; }
        private static FailedValidationResponse FailedValidationResponseModel { get; }

        static BaseResponseModelBuilder()
        {
            FailedResponseModel = BuildChakadFailedResponseModel();
            FailedValidationResponseModel = BuildChakadFailedValidationResponseModel();
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt() }, FailedResponseModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedValidationModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt() }, FailedValidationResponseModel.ToJson())
                };

                return theoryData;
            }
        }

        private static FailedResponse BuildChakadFailedResponseModel()
        {
            return new FailedResponse()
            {
                ErrorCode = "ICH104",
                ErrorMessage = "Owner customer has bounced cheque"
            };
        }

        private static FailedValidationResponse BuildChakadFailedValidationResponseModel()
        {
            return new FailedValidationResponse()
            {
                ErrorCode = "SYS101",
                ErrorMessage = new Dictionary<string, string>
                {
                    { "accountOwners[0].idType", "must not be empty" },
                    { "accountOwners[0].shahabId", "shahab id is not valid" }
                }
            };
        }
    }
}
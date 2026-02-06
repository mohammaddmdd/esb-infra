using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using System.Collections.Generic;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.DigitalCheckBookRequest.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        private static ChakadFailedResponseModel FailedResponseModel { get; }
        private static ChakadFailedValidationResponseModel FailedValidationResponseModel { get; }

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

        private static ChakadFailedResponseModel BuildChakadFailedResponseModel()
        {
            return new ChakadFailedResponseModel()
            {
                ErrorCode = "ICH104",
                ErrorMessage = "Owner customer has bounced cheque"
            };
        }

        private static ChakadFailedValidationResponseModel BuildChakadFailedValidationResponseModel()
        {
            return new ChakadFailedValidationResponseModel()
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

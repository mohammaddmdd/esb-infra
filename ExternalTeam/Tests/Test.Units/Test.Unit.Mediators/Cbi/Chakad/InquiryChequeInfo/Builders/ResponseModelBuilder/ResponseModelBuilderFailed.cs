using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Shared;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {        
        public static ChakadFailedValidationResponseTest UnsuccessValidation { get; }
        public static ChakadFailedResponseTest UnsuccessResponse { get; }

        static ResponseModelBuilderFailed()
        {            
            UnsuccessValidation = BuildUnsuccessValidationModel();
            UnsuccessResponse = BuildUnsuccessModel();            
        }       

        public static TheoryData<InputTest> FailedValidationModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt() },UnsuccessValidation.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }    

        private static ChakadFailedValidationResponseTest BuildUnsuccessValidationModel()
        {
            return new ChakadFailedValidationResponseTest()
            {
                ErrorCode = ChakadChequeTransferConsts.Sys101,
                ErrorMessage = new Dictionary<string, string>()
               {
                   { $"{RandomGenerator.StringMaker.Get()}[0].{RandomGenerator.StringMaker.Get()}", RandomGenerator.StringMaker.Get() }
               }
            };
        }

        private static ChakadFailedResponseTest BuildUnsuccessModel()
        {
            return new ChakadFailedResponseTest()
            {
                ErrorCode = ChakadChequeTransferConsts.Sys101,
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

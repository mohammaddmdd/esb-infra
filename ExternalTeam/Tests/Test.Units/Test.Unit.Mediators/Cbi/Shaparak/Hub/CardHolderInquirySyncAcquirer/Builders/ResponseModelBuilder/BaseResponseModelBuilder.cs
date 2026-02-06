using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }
        public static ResponseTest InvalidModel { get; }
        public static ResponseTest FailureModelTransactionNotFound { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = ValidModelBuilder();
            InvalidModel = InvalidModelBuilder();
            FailureModelTransactionNotFound = TransactionNotFoundModelBuilder();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },InvalidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseTest ValidModelBuilder()
        {
            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.StringMaker.Get(),
                RegistrationDate = RandomGenerator.StringMaker.Get(),
                TransactionDate = RandomGenerator.StringMaker.Get(),
                Stan = RandomGenerator.StringMaker.Get(),
                Rrn = RandomGenerator.StringMaker.Get(),
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                CardHolderName = RandomGenerator.StringMaker.Get(),
                ApprovalCode = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.Get(),
                SecurityFactor = RandomGenerator.StringMaker.Get(),
                Status = "1",
                Errors = null
            };
        }

        private static ResponseTest InvalidModelBuilder()
        {
            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.StringMaker.Get(),
                RegistrationDate = RandomGenerator.StringMaker.Get(),
                TransactionDate = RandomGenerator.StringMaker.Get(),
                Stan = RandomGenerator.StringMaker.Get(),
                Rrn = RandomGenerator.StringMaker.Get(),
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                CardHolderName = RandomGenerator.StringMaker.Get(),
                ApprovalCode = string.Empty,
                Amount = RandomGenerator.StringMaker.Get(),
                SecurityFactor = RandomGenerator.StringMaker.Get(),
                Status = "2",
                Errors = new List<Models.SubModels.ShaparakErrorTest>
                {
                    new Models.SubModels.ShaparakErrorTest
                    {
                        ErrorCode = "16",
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = RandomGenerator.StringMaker.Get(),
                        OriginalValue = RandomGenerator.StringMaker.Get(),
                        ExtraData = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }

        private static ResponseTest TransactionNotFoundModelBuilder()
        {
            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.StringMaker.Get(),
                RegistrationDate = RandomGenerator.StringMaker.Get(),
                TransactionDate = RandomGenerator.StringMaker.Get(),
                Stan = RandomGenerator.StringMaker.Get(),
                Rrn = RandomGenerator.StringMaker.Get(),
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                CardHolderName = RandomGenerator.StringMaker.Get(),
                ApprovalCode = string.Empty,
                Amount = RandomGenerator.StringMaker.Get(),
                SecurityFactor = RandomGenerator.StringMaker.Get(),
                Status = "3",
                Errors = new List<Models.SubModels.ShaparakErrorTest>
                {
                    new Models.SubModels.ShaparakErrorTest
                    {
                        ErrorCode = RandomGenerator.StringMaker.Get(),
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = RandomGenerator.StringMaker.Get(),
                        OriginalValue = RandomGenerator.StringMaker.Get(),
                        ExtraData = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }
    }
}

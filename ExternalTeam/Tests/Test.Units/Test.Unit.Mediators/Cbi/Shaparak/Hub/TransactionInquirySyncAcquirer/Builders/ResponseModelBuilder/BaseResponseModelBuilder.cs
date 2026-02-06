using System;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessModel { get; }
        public static ResponseTest FailedModel { get; }
        public static ResponseTest TransactionNotFoundModel { get; }
        public static ResponseTest InProgressModel { get; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
            FailedModel = BuildFailedModel();
            TransactionNotFoundModel = BuildTransactionNotFoundModel();
            InProgressModel = BuildInProgressModel();
        }

        private static ResponseTest BuildSuccessModel()
        {
            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                Status = "1",
                RegistrationDate = (DateTime.Now - dateTime).TotalMilliseconds.ToSafeString(),
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get().ToSafeString(),
                Rrn = RandomGenerator.StringMaker.GetNumeric(5),
                SecurityFactor = RandomGenerator.StringMaker.Get(),
                Stan = RandomGenerator.StringMaker.GetNumeric(3),
                TransactionId = RandomGenerator.StringMaker.Get(),
                TransactionType = RandomGenerator.StringMaker.Get(),
                TransactionDate = (DateTime.Now - dateTime).TotalMilliseconds.ToSafeString(),
                Errors = new List<ResponseErrorTest>()
            };
        }

        private static ResponseTest BuildFailedModel()
        {
            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                TransactionType = "8",
                Status = "2",
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest
                    {
                        ErrorCode = "2",
                        ErrorDescription = "transactionId format is invalid",
                        ReferenceName = "transactionId",
                        OriginalValue = RandomGenerator.StringMaker.Get(),
                        ExtraData = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }

        private static ResponseTest BuildTransactionNotFoundModel()
        {
            return new ResponseTest
            {
                TransactionId = RandomGenerator.StringMaker.Get(),
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                Status = "3"
            };
        }

        private static ResponseTest BuildInProgressModel()
        {
            return new ResponseTest
            {
                TransactionId = RandomGenerator.StringMaker.Get(),
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                Status = "0"
            };
        }
    }
}

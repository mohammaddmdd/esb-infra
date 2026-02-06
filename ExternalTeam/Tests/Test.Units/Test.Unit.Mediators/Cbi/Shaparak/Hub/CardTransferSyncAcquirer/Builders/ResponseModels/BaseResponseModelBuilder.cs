using System;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Models.SubModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Builders.ResponseModels
{
    public class ResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }
        public static ResponseTest FailedTrackingNumberError { get; }
        public static ResponseTest FailedServerError { get; }
        public static ResponseTest FailedTrackingNumberAndServerError { get; }
        public static ResponseTest FailedTrackingNumberAndCellphoneError { get; }
        public static ResponseTest FailedServerAndAccessError { get; }
        public static ResponseTest FailedConflictError { get; }
        public static ResponseTest FailedTrackingNumberAndConflictError { get; }
        public static ResponseTest FailedServerAndConflictError { get; }
        public static ResponseTest FailedServerAndTrackingNumberAndConflictError { get; }

        static ResponseModelBuilder()
        {
            SuccessResponse = BuildSuccessResponseModel();
            FailedTrackingNumberError = BuildFailedTrackingNumberErrorModel();
            FailedServerError = BuildFailedServerErrorModel();
            FailedTrackingNumberAndServerError = BuildFailedTrackingNumberAndServerErrorModel();
            FailedTrackingNumberAndCellphoneError = BuildFailedTrackingNumberAndCellphoneErrorModel();
            FailedServerAndAccessError = BuildFailedServerAndAccessErrorModel();
            FailedConflictError = BuildFailedConflictErrorModel();
            FailedTrackingNumberAndConflictError = BuildFailedTrackingNumberAndConflictErrorModel();
            FailedServerAndConflictError = BuildFailedServerAndConflictErrorModel();
            FailedServerAndTrackingNumberAndConflictError = BuildFailedServerAndTrackingNumberAndConflictErrorModel();
        }

        private static ResponseTest BuildSuccessResponseModel()
        {
            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                Status = 2,
                RegistrationDate = (DateTime.Now - dateTime).TotalMilliseconds,
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                ApprovalCode = RandomGenerator.StringMaker.Get(),
                Errors = new List<ResponseErrorTest>()
            };
        }

        private static ResponseTest BuildFailedTrackingNumberErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                       ErrorCode = 2,
                       ErrorDescription = RandomGenerator.StringMaker.Get(),
                       ReferenceName = "trackingNumber"
                    }
                }
            };
        }

        private static ResponseTest BuildFailedServerErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                        ErrorCode = 10,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }

        private static ResponseTest BuildFailedTrackingNumberAndServerErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                       ErrorCode = 2,
                       ErrorDescription = RandomGenerator.StringMaker.Get(),
                       ReferenceName = "trackingNumber"
                    },
                    new ResponseErrorTest()
                    {
                        ErrorCode = 10,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }

        private static ResponseTest BuildFailedTrackingNumberAndCellphoneErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                       ErrorCode = 2,
                       ErrorDescription = RandomGenerator.StringMaker.Get(),
                       ReferenceName = "trackingNumber"
                    },
                    new ResponseErrorTest()
                    {
                        ErrorCode = 2,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = "cellphoneNumber"
                    }
                }
            };
        }

        private static ResponseTest BuildFailedServerAndAccessErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                        ErrorCode = 10,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                    },
                    new ResponseErrorTest()
                    {
                        ErrorCode = 12,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }

        private static ResponseTest BuildFailedConflictErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                        ErrorCode = 4,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = "trackingNumber:mainNationalId"
                    }
                }
            };
        }

        private static ResponseTest BuildFailedTrackingNumberAndConflictErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                       ErrorCode = 2,
                       ErrorDescription = RandomGenerator.StringMaker.Get(),
                       ReferenceName = "trackingNumber"
                    },
                    new ResponseErrorTest()
                    {
                        ErrorCode = 4,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = "trackingNumber:mainNationalId"
                    }
                }
            };
        }

        private static ResponseTest BuildFailedServerAndConflictErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                        ErrorCode = 10,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                    },
                    new ResponseErrorTest()
                    {
                        ErrorCode = 4,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = "trackingNumber:mainNationalId"
                    }
                }
            };
        }

        private static ResponseTest BuildFailedServerAndTrackingNumberAndConflictErrorModel()
        {
            return new ResponseTest
            {
                Status = 1,
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest()
                    {
                        ErrorCode = 10,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                    },
                    new ResponseErrorTest()
                    {
                       ErrorCode = 2,
                       ErrorDescription = RandomGenerator.StringMaker.Get(),
                       ReferenceName = "trackingNumber"
                    },
                    new ResponseErrorTest()
                    {
                        ErrorCode = 4,
                        ErrorDescription = RandomGenerator.StringMaker.Get(),
                        ReferenceName = "trackingNumber:mainNationalId"
                    }
                }
            };
        }
    }
}

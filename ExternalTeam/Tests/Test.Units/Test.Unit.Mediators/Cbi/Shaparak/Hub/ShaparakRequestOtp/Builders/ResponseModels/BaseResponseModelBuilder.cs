using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Shares;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Builders.ResponseModels

{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }
        public static ResponseTest InvalidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            InvalidModel = BuildInvalidModel();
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
        private static ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                DeliveryChannels = new[]
                {
                    new DeliveryChannelTestResponse
                    {
                        ChannelAdditionalData = RandomGenerator.StringMaker.GetDateTimeNow(),
                        ChannelType = RandomGenerator.IntegerMaker.Get(),
                    }
                },
                RegistrationDate = MediatorConstTest.TimeSpan,
                RequestId = RandomGenerator.StringMaker.GetNumeric(15),
                Status = MediatorConstTest.SuccessStatus,
                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(13),
            };
        }
        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                Errors = new ErrorTestResponse[] {
                    new ErrorTestResponse
                    {
                        ErrorCode =MediatorConstTest.HarimErrorCode,
                        ErrorDescription =RandomGenerator.StringMaker.Get(),
                        ExtraData =RandomGenerator.StringMaker.Get(),
                        OriginalValue=RandomGenerator.StringMaker.Get(10),
                        ReferenceName=MediatorConstTest.Stan
                    }
                },
                RegistrationDate = MediatorConstTest.TimeSpan,
                RequestId = RandomGenerator.StringMaker.GetNumeric(15),
                Status = MediatorConstTest.UnsuccessStatus,
                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(13),
            };
        }
    }
}

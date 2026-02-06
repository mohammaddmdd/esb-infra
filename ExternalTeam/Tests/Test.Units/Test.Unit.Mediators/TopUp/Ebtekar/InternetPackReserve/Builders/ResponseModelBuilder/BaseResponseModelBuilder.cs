using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Shares;

namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }

        public static ResponseTest UnsuccessChargingNotPossibleResponse { get; }
        public static ResponseTest UnsuccessReferenceErrorResponse { get; }
        public static ResponseTest UnsuccessRechargeProfileResponse { get; }
        public static ResponseTest UnsuccessUnmappedErrorResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessResult();
            UnsuccessChargingNotPossibleResponse = FailedChargingCurrentlyIsNotPossibleBuilder();
            UnsuccessReferenceErrorResponse = FailedReferenceErrorDescriptionBuilder();
            UnsuccessRechargeProfileResponse = FailedRechargeProfileNotFoundBuilder();
            UnsuccessUnmappedErrorResponse = FailedUnmappedErrorBuilder();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessChargingNotPossibleModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessChargingNotPossibleResponse.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnsuccessReferenceErrorModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessReferenceErrorResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessRechargeProfileModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessRechargeProfileResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessUnmappedErrorModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessUnmappedErrorResponse.ToJson())
                };

                return theoryData;
            }
        }
        public static ResponseTest SuccessResult() => GenerateResponseData(MediatorConstTest.EbtekarSaleSuccess);

        public static ResponseTest FailedChargingCurrentlyIsNotPossibleBuilder() => GenerateResponseData(MediatorConstTest.ChargingCurrentlyIsNotPossible);

        public static ResponseTest FailedReferenceErrorDescriptionBuilder() => GenerateResponseData(MediatorConstTest.ReferenceErrorDescription);
        public static ResponseTest FailedRechargeProfileNotFoundBuilder() => GenerateResponseData(MediatorConstTest.RechargeProfileNotFound);
        public static ResponseTest FailedUnmappedErrorBuilder()
        {
            return new ResponseTest
            {
                ResultCode = RandomGenerator.StringMaker.GetNumeric(8).ToSafeInt(),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                BillAmount = RandomGenerator.LongMaker.Get(),
                Discount = RandomGenerator.LongMaker.Get(),
                Operator = RandomGenerator.StringMaker.Get(3),
                SaleId = RandomGenerator.LongMaker.Get().ToString(),
                TelNo = RandomGenerator.StringMaker.GetNumeric(10),
                Vat = RandomGenerator.LongMaker.Get(),
            };
        }

        private static ResponseTest GenerateResponseData(string rscode)
        {
            return new ResponseTest
            {
                ResultCode = rscode.ToSafeInt(),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                BillAmount = RandomGenerator.LongMaker.Get(),
                Discount = RandomGenerator.LongMaker.Get(),
                Operator = RandomGenerator.StringMaker.Get(3),
                SaleId = RandomGenerator.LongMaker.Get().ToString(),
                TelNo = RandomGenerator.StringMaker.GetNumeric(10),
                Vat = RandomGenerator.LongMaker.Get(),
            };
        }
    }
}

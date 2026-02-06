using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.Sale.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.Sale.Shares;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Sale.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }

        public static ResponseTest UnsuccessChargingNotPossibleResponse { get; }
        public static ResponseTest UnsuccessReferenceErrorResponse { get; }
        public static ResponseTest UnsuccessRechargeProfileResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessResult();
            UnsuccessChargingNotPossibleResponse = FailedChargingCurrentlyIsNotPossibleBuilder();
            UnsuccessReferenceErrorResponse = FailedReferenceErrorDescriptionBuilder();
            UnsuccessRechargeProfileResponse = FailedRechargeProfileNotFoundBuilder();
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
        public static ResponseTest SuccessResult()
        {
            return new ResponseTest
            {
                ResultCode = MediatorConstTest.EbtekarSaleSuccess,
                CommandStatus = RandomGenerator.StringMaker.Get(),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                OrigResponseMessage = RandomGenerator.StringMaker.Get(),
                SaleID = RandomGenerator.LongMaker.Get().ToString(),
                TransactionID = RandomGenerator.StringMaker.GetTransactionId4Parts()
            };
        }

        public static ResponseTest FailedChargingCurrentlyIsNotPossibleBuilder()
        {
            return new ResponseTest
            {
                ResultCode = MediatorConstTest.ChargingCurrentlyIsNotPossible,
                CommandStatus = RandomGenerator.StringMaker.Get(),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                OrigResponseMessage = RandomGenerator.StringMaker.Get(),
                SaleID = RandomGenerator.LongMaker.Get().ToString(),
                TransactionID = RandomGenerator.StringMaker.GetTransactionId4Parts()
            };
        }
        public static ResponseTest FailedReferenceErrorDescriptionBuilder()
        {
            return new ResponseTest
            {
                ResultCode = MediatorConstTest.ReferenceErrorDescription,
                CommandStatus = RandomGenerator.StringMaker.Get(),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                OrigResponseMessage = RandomGenerator.StringMaker.Get(),
                SaleID = RandomGenerator.LongMaker.Get().ToString(),
                TransactionID = RandomGenerator.StringMaker.GetTransactionId4Parts()
            };
        }
        public static ResponseTest FailedRechargeProfileNotFoundBuilder()
        {
            return new ResponseTest
            {
                ResultCode = MediatorConstTest.RechargeProfileNotFound,
                CommandStatus = RandomGenerator.StringMaker.Get(),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                OrigResponseMessage = RandomGenerator.StringMaker.Get(),
                SaleID = RandomGenerator.LongMaker.Get().ToString(),
                TransactionID = RandomGenerator.StringMaker.GetTransactionId4Parts()
            };
        }
    }
}

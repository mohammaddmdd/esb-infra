using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Shares;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }

        public static ResponseTest UnsuccessChargingNotPossibleResponse { get; }
        public static ResponseTest UnsuccessReferenceErrorResponse { get; }
        public static ResponseTest UnsuccessRechargeProfileResponse { get; }
        public static ResponseTest UnsuccessUnmappedResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessResult();
            UnsuccessChargingNotPossibleResponse = FailedChargingCurrentlyIsNotPossibleBuilder();
            UnsuccessReferenceErrorResponse = FailedReferenceErrorDescriptionBuilder();
            UnsuccessRechargeProfileResponse = FailedRechargeProfileNotFoundBuilder();
            UnsuccessUnmappedResponse = FailedUnmappedBuilder();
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

        public static TheoryData<InputTest> UnsuccessUnmappedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessUnmappedResponse.ToJson())
                };

                return theoryData;
            }
        }
        public static ResponseTest SuccessResult()
        {
            return new ResponseTest
            {
                Result = MediatorConstTest.EbtekarSaleSuccess,
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                PackageList = GetPackages()
            };
        }

        private static List<InternetPackageViewModelResponseTest> GetPackages()
        {
            var list = new List<InternetPackageViewModelResponseTest>();
            for (int i = 0; i < 3; i++)
            {
                list.Add(new InternetPackageViewModelResponseTest()
                {
                    BestSeller = Faker.Boolean.Random(),
                    DailyCapacity = RandomGenerator.LongMaker.Get(),
                    IsNew = Faker.Boolean.Random(),
                    IsSpecial = Faker.Boolean.Random(),
                    Name = RandomGenerator.StringMaker.Get(),
                    NightlyCapacity = RandomGenerator.LongMaker.Get(),
                    OtherPrivilege = null,
                    PackageCost = RandomGenerator.LongMaker.Get(),
                    PackageDesc = RandomGenerator.StringMaker.Get(),
                    PackageType = RandomGenerator.StringMaker.GetNumeric(6),
                    Period = RandomGenerator.LongMaker.Get(),
                    SystemName = RandomGenerator.StringMaker.Get(),
                    Systems = RandomGenerator.LongMaker.Get()
                });
            }
            return list;
        }


        public static ResponseTest FailedChargingCurrentlyIsNotPossibleBuilder()
        {
            return new ResponseTest
            {
                Result = MediatorConstTest.ChargingCurrentlyIsNotPossible,
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                PackageList = null
            };
        }
        public static ResponseTest FailedUnmappedBuilder()
        {
            return new ResponseTest
            {
                Result = RandomGenerator.StringMaker.GetNumeric(7),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                PackageList = null
            };
        }
        public static ResponseTest FailedReferenceErrorDescriptionBuilder()
        {
            return new ResponseTest
            {
                Result = MediatorConstTest.ReferenceErrorDescription,
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                PackageList = null
            };
        }
        public static ResponseTest FailedRechargeProfileNotFoundBuilder()
        {
            return new ResponseTest
            {
                Result = MediatorConstTest.RechargeProfileNotFound,
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                PackageList = null
            };
        }
    }
}
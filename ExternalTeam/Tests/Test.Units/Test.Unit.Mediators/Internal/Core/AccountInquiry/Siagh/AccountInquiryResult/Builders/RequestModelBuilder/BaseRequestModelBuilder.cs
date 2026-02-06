using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Models;
using System;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InternalAccountInquiryTest ValidModel { get; }
        public static InternalAccountInquiryTest InvalidModel { get; }
        public static InternalErrorTest InvalidSepahModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            InvalidModel = BuildUnsuccessModel();
            InvalidSepahModel = BuildUnsuccessSepahModel();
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
        public static TheoryData<InputTest> UnsuccessSepahModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },InvalidSepahModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InternalAccountInquiryTest BuildValidModel()
        {
            return new InternalAccountInquiryTest()
            {
                AccountStatus = RandomGenerator.IntegerMaker.Get(0, 1),
                AvailableBalance = RandomGenerator.IntegerMaker.Get(100000, 999999),
                Persons = new List<InternalPersonTest>
                {
                    new InternalPersonTest
                    {
                        FirstName =Faker.Name.First(),
                        LastName =Faker.Name.Last(),
                        OwnerPercent = RandomGenerator.IntegerMaker.Get(),
                        PersonCode = RandomGenerator.StringMaker.GetNumeric(7),
                        PersonType =RandomGenerator.IntegerMaker.Get(1,4)
                    }
                },
                TotalBalance = RandomGenerator.IntegerMaker.Get(100000, 999999),
            };
        }

        private static InternalAccountInquiryTest BuildUnsuccessModel()
        {
            return new InternalAccountInquiryTest()
            {
                ErrorCode = 0,
                ErrorMessage = RandomGenerator.StringMaker.Get(),
            };
        }

        internal static InternalErrorTest BuildUnsuccessSepahModel()
        {
            return new InternalErrorTest()
            {
                ErrorCode = 0,
                ErrorMessage = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

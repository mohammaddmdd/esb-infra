using System;
using Xunit;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModelCustomerNumber { get; }
        public static InputRequestTest ValidModelNationalCode { get; }
        static BaseRequestModelBuilder()
        {
            ValidModelCustomerNumber = BuildValidModelCustomerNumber();
            ValidModelNationalCode = BuildValidModelNationalCode();
        }

        public static TheoryData<InputTest> SuccessModelCustomerNumber
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModelCustomerNumber.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> SuccessModelNationalCode
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModelNationalCode.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModelCustomerNumber()
        {
            return new InputRequestTest()
            {
                CustomerNumbers =new List<string> { RandomGenerator.StringMaker.GetNumeric(7) }
            };
        }
        private static InputRequestTest BuildValidModelNationalCode()
        {
            return new InputRequestTest()
            {
                NationalCodes = new List<string> { RandomGenerator.StringMaker.GetNumeric(7) }
            };
        }
    }
}

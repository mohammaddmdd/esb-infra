using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                Customers = CustomersBuilder()
            };
        }

        private static List<CustomerInputRequestTest> CustomersBuilder()
        {
            return new List<CustomerInputRequestTest>()
            {
                new CustomerInputRequestTest
                { 
                    ShahabId=RandomGenerator.StringMaker.GetNumeric(16),
                    IdCode=RandomGenerator.StringMaker.GetNumeric(10),
                    IdType=RandomGenerator.IntegerMaker.Get(1,4)
                },
                new CustomerInputRequestTest
                {
                    ShahabId=RandomGenerator.StringMaker.GetNumeric(16),
                    IdCode=RandomGenerator.StringMaker.GetNumeric(10),
                    IdType=RandomGenerator.IntegerMaker.Get(1,4)
                },
            };
        }        
    }
}



using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Shared;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static QueueResultTest NotOkStatus()
        {
            return new QueueResultTest()
            {
                Body = new BodyResultTest() { IsSuccess = false }.ToJson(),
                ContentType = MediatorConstTest.JsonContentType,
                StatusCode = System.Net.HttpStatusCode.Unauthorized,
            };
        }
        public static QueueResultTest Unsuccess()
        {
            return new QueueResultTest()
            {
                Body = new BodyResultTest() { IsSuccess = false }.ToJson(),
                ContentType = MediatorConstTest.JsonContentType,
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }
        public static QueueResultTest EmptyResult()
        {
            return new QueueResultTest()
            {
                Body = new BodyResultTest()
                {
                    IsSuccess = true,
                    RsCode = 1,
                    ResultData = new List<SearchCustomerByNumberResultTest> { }
                }.ToJson(),
                ContentType = MediatorConstTest.JsonContentType,
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }
        public static QueueResultTest SuccessResult()
        {
            return new QueueResultTest
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                ContentType = MediatorConstTest.JsonContentType,
                Body = (new BodyResultTest
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = 1,
                    ResultData = new List<SearchCustomerByNumberResultTest> {
                        new SearchCustomerByNumberResultTest
                        {
                            IsSuccess=true,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode=1,
                            ResultData=
                                new SearchCustomerByNumberResultDataTest()
                                {
                                    CustomerType= MediatorConstTest.RealCustomer,
                                    NationalCode=RandomGenerator.StringMaker.GetNumeric(10),
                                    Shahab=RandomGenerator.StringMaker.GetNumeric(10)
                                }
                        }
                    }
                }).ToJson(),
            };
        }
        public static QueueResultTest SuccessResultUncompleteCustomer()
        {
            return new QueueResultTest
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                ContentType = MediatorConstTest.JsonContentType,
                Body = (new BodyResultTest
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = 1,
                    ResultData = new List<SearchCustomerByNumberResultTest> {
                        new SearchCustomerByNumberResultTest
                        {
                            IsSuccess=true,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode=1,
                            ResultData=
                                new SearchCustomerByNumberResultDataTest()
                                {
                                    CustomerType= MediatorConstTest.RealCustomer,
                                    NationalCode=RandomGenerator.StringMaker.GetNumeric(10),
                                    Shahab=null
                                }
                        }
                    }
                }).ToJson(),
            };
        }
    }
}

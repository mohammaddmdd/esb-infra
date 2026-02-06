using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Shared;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static QueueResponseTest NotOkStatus()
        {
            return new QueueResponseTest()
            {
                Body = new ResponseTest() { IsSuccess = false }.ToJson(),
                ContentType = CustomerDeactivationConst.JsonContentType,
                StatusCode = System.Net.HttpStatusCode.Unauthorized,
            };
        }
        public static QueueResponseTest Unsuccess()
        {
            return new QueueResponseTest()
            {
                Body = new ResponseTest() { IsSuccess = false }.ToJson(),
                ContentType = CustomerDeactivationConst.JsonContentType,
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }
        public static QueueResponseTest EmptyResult()
        {
            return new QueueResponseTest()
            {
                Body = new ResponseTest()
                {
                    IsSuccess = true,
                    RsCode = 1,
                    ResultData = new List<SearchCustomerByNumberResponseTest> { }
                }.ToJson(),
                ContentType = CustomerDeactivationConst.JsonContentType,
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }
        public static QueueResponseTest SuccessResult()
        {
            return new QueueResponseTest
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                ContentType = CustomerDeactivationConst.JsonContentType,
                Body = (new ResponseTest
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = 1,
                    ResultData = new List<SearchCustomerByNumberResponseTest> {
                        new SearchCustomerByNumberResponseTest
                        {
                            IsSuccess=true,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode=1,
                            ResultData=
                                new ResponseResultDataTest()
                                {
                                    CustomerType= CustomerDeactivationConst.RealCustomer,
                                    NationalCode="10500004421",//RandomGenerator.StringMaker.GetNumeric(10),
                                    Shahab=RandomGenerator.StringMaker.GetNumeric(16)
                                }
                        }
                    }
                }).ToJson(),
            };
        }
        public static QueueResponseTest SuccessResultUncompleteCustomer()
        {
            return new QueueResponseTest
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                ContentType = CustomerDeactivationConst.JsonContentType,
                Body = (new ResponseTest
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = 1,
                    ResultData = new List<SearchCustomerByNumberResponseTest> {
                        new SearchCustomerByNumberResponseTest
                        {
                            IsSuccess=true,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode=1,
                            ResultData=
                                new ResponseResultDataTest()
                                {
                                    CustomerType= CustomerDeactivationConst.RealCustomer,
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

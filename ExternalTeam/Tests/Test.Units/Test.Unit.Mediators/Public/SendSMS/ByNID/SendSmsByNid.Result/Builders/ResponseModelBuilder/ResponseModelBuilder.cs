using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static QueueResponseTest ValidModel { get; }
        public static QueueResponseTest FailedStatusModel { get; }
        public static QueueResponseTest FailedItemStatusModel { get; }

        static ResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            FailedStatusModel = BuildFailedStatusModel();
            FailedItemStatusModel = BuildFailedItemStatusModel();
        }

        public static TheoryData<InputTest> SuccessfullyTheory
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

        public static TheoryData<InputTest> FailedStatusTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, FailedStatusModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedItemStatusTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, FailedItemStatusModel.ToJson())
                };

                return theoryData;
            }
        }

        private static QueueResponseTest BuildValidModel()
        {
            var body = new SearchCustomerSuccessResponseBodyTest
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = new List<SearchCustomerSuccessResultTest>
                    {
                        new SearchCustomerSuccessResultTest
                        {
                            RsCode = 1,
                            IsSuccess = true,
                            ResultData = new CustomerTest
                            {
                                CellPhoneNumber = RandomGenerator.StringMaker.GetNumeric(11)
                            }
                        },
                    new SearchCustomerSuccessResultTest
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        ResultData = new CustomerTest
                            {
                                CellPhoneNumber = RandomGenerator.StringMaker.GetNumeric(11)
                            }
                        }
                    }
            };
            return new QueueResponseTest
            {
                Body = body.ToJson(),
                ContentType = "application/json",
                StatusCode = 200,
                Headers = new List<SearchCustomerReponseHeaderTest>
                {
                    new SearchCustomerReponseHeaderTest  {Key = "Response-Schema",Value="endpoint" }
                }
            };
        }

        private static QueueResponseTest BuildFailedStatusModel()
        {
            return new QueueResponseTest
            {
                ContentType = "application/json",
                StatusCode = 400
            };
        }

        private static QueueResponseTest BuildFailedItemStatusModel()
        {
            var body = new SearchCustomerFailedResponseBodyTest
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = new List<SearchCustomerFailedResultTest>
                    {
                        new SearchCustomerFailedResultTest
                        {
                            IsSuccess =false,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode = 1676
                        }
                    }
            };
            return new QueueResponseTest
            {
                Body = body.ToJson(),
                ContentType = "application/json",
                StatusCode = 200,
                Headers = new List<SearchCustomerReponseHeaderTest>
                {
                    new SearchCustomerReponseHeaderTest  {Key = "Response-Schema",Value="endpoint" }
                }
            };
        }
    }
}

using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using Test.Unit.Mediators.TopUp.InquiryResult.Models;
using Test.Unit.Mediators.TopUp.InquiryResult.Models.SubModels;
using Test.Unit.Mediators.TopUp.InquiryResult.Shares;

namespace Test.Unit.Mediators.TopUp.InquiryResult.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
        public static QueueInputRequestTest ValidQueueModel { get; }
        public static QueueInputRequestTest EmptyBodyModel { get; }
        public static QueueInputRequestTest UnsuccessBodyModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidQueueModel = BuildValidQueueModel();
            EmptyBodyModel = BuildEmptyBodyModel();
            UnsuccessBodyModel = BuildUnsuccessBodyModel();
        }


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
        public static TheoryData<InputTest> EmptyQueueBodyModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, EmptyBodyModel.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnsuccessQueueBodyModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, UnsuccessBodyModel.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> SuccessQueueBodyModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidQueueModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                Company = RandomGenerator.IntegerMaker.Get(1, 3)
            };
        }

        private static QueueInputRequestTest BuildEmptyBodyModel()
        {
            return new QueueInputRequestTest()
            {
                Body = string.Empty,
                ContentType = RandomGenerator.StringMaker.Get(),
                Headers = new List<Header>() {
                    new Header()
                    {
                        Key = RandomGenerator.StringMaker.Get(5),
                        Value = RandomGenerator.StringMaker.Get(5)
                    }
                },
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }

        private static QueueInputRequestTest BuildUnsuccessBodyModel()
        {
            return new QueueInputRequestTest()
            {
                Body = (new QueueBodyTest
                {
                    IsSuccess = false,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = (int)RsCodeTypeTest.InvalidOrganization,
                }).ToJson(),
                ContentType = RandomGenerator.StringMaker.Get(),
                Headers = new List<Header>() {
                    new Header()
                    {
                        Key = RandomGenerator.StringMaker.Get(5),
                        Value = RandomGenerator.StringMaker.Get(5)
                    }
                },
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }
        private static QueueInputRequestTest BuildValidQueueModel()
        {
            return new QueueInputRequestTest()
            {
                Body = (new QueueBodyTest
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = (int)RsCodeTypeTest.SuccessResult,
                    ResultData = new QueueResultDataTest()
                    {
                        TransactionID = RandomGenerator.StringMaker.GetTransactionId4Parts()
                    }
                }).ToJson(),
                ContentType = RandomGenerator.StringMaker.Get(),
                Headers = new List<Header>() {
                    new Header()
                    {
                        Key = RandomGenerator.StringMaker.Get(5),
                        Value = RandomGenerator.StringMaker.Get(5)
                    }
                },
                StatusCode = System.Net.HttpStatusCode.OK,
            };
        }
    }
}

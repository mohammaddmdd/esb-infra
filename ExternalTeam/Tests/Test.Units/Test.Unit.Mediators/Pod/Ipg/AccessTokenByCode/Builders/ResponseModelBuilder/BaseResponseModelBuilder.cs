using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.AccessTokenByCode.Models;
using System;

namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByCode.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        private static Response ValidSuccessModel { get; }
        private static Response ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidSuccessModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = 0,
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseResult
                {
                    Result = new ResponseTokenData { AccessToken = RandomGenerator.StringMaker.Get(20), DeviceUid = RandomGenerator.StringMaker.GetNumeric(5), ExpiresIn = RandomGenerator.LongMaker.Get(), IdToken = RandomGenerator.StringMaker.Get(300), RefreshToken = RandomGenerator.StringMaker.Get(30), Scope = RandomGenerator.StringMaker.Get(5), TokenType = RandomGenerator.StringMaker.Get(5) }.ToJson(),
                    Header = new ResponseHeader()
                    {
                        XReferenceNumber = Guid.NewGuid().ToString(),
                        CacheControl = RandomGenerator.StringMaker.Get(30),
                        AccessControlAllowOrigin = "*",
                        AccessControlAllowCredentials = RandomGenerator.StringMaker.Get(5),
                        AccessControlAllowMethods = RandomGenerator.StringMaker.Get(30),
                        Pragma = RandomGenerator.StringMaker.Get(5),
                        Expires = RandomGenerator.StringMaker.GetNumeric(2),
                        Date = RandomGenerator.StringMaker.GetDateTimeNow(),
                        AccessControlAllowHeaders = RandomGenerator.StringMaker.Get(20),
                        ContentType = RandomGenerator.StringMaker.Get(5)
                    },
                    StatusCode = 200
                }
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = 0,
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseResult
                {
                    Result = new ResponseTokenData { Error = "invalid_grant", ErrorDescription = "Invalid or expired code" }.ToJson(),
                    Header = new ResponseHeader()
                    {
                        XReferenceNumber = Guid.NewGuid().ToString(),
                        CacheControl = RandomGenerator.StringMaker.Get(30),
                        AccessControlAllowOrigin = "*",
                        AccessControlAllowCredentials = RandomGenerator.StringMaker.Get(5),
                        AccessControlAllowMethods = RandomGenerator.StringMaker.Get(30),
                        Pragma = RandomGenerator.StringMaker.Get(5),
                        Expires = RandomGenerator.StringMaker.GetNumeric(2),
                        Date = RandomGenerator.StringMaker.GetDateTimeNow(),
                        AccessControlAllowHeaders = RandomGenerator.StringMaker.Get(20),
                        ContentType = RandomGenerator.StringMaker.Get(5)
                    },
                    StatusCode = 400
                }
            };
        }
    }
}

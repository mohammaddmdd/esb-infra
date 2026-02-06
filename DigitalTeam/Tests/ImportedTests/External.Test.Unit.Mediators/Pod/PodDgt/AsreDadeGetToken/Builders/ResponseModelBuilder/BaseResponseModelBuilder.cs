using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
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


        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.IntegerMaker.Get(0,0).ToString(),
                HasError = false,
                Message = RandomGenerator.StringMaker.Get(),
                MessageId = RandomGenerator.LongMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = new ResponseResult()
                {
                    StatusCode = RandomGenerator.LongMaker.Get(),
                    Header = new ResponseHeader()
                    {
                        KeepAlive = RandomGenerator.StringMaker.Get(),
                        ARPoweredBy = RandomGenerator.StringMaker.Get(),
                        ARATIME = RandomGenerator.StringMaker.Get(),
                        Server = RandomGenerator.StringMaker.Get(),
                        Connection = RandomGenerator.StringMaker.Get(),
                        Upgrade = RandomGenerator.StringMaker.Get(),
                        Date = RandomGenerator.StringMaker.Get(),
                        Pragma = RandomGenerator.StringMaker.Get(),
                        AcceptRanges = RandomGenerator.StringMaker.Get(),
                        ARRequestID = RandomGenerator.StringMaker.Get(),
                        CacheControl = RandomGenerator.StringMaker.Get(),
                        ARSID = RandomGenerator.StringMaker.Get(),
                        Vary = RandomGenerator.StringMaker.Get(),
                        Expires = RandomGenerator.StringMaker.Get(),
                        XXSSProtection = RandomGenerator.StringMaker.Get(),
                        ContentType = RandomGenerator.StringMaker.Get()
                    },
                    Result = new ResponseAuthorization()
                    {
                        AccessToken = RandomGenerator.StringMaker.Get(),
                        ExpirationTime = RandomGenerator.LongMaker.Get(),
                        TokenType = RandomGenerator.StringMaker.Get()
                    }.ToJson()



                }
            };
        }
    }
}

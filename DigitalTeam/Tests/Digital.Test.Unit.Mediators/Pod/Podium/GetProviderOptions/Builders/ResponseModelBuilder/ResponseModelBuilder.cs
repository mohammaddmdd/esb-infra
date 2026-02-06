using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> ServiceDown
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildServiceDownModel().ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = true,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Result = new ResponseResult()
                {
                    Result = RandomGenerator.StringMaker.Get()
                }
            };
        }

        private static Response BuildServiceDownModel()
        {
            return new Response()
            {
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = false,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Result = new ResponseResult()
                {
                    Result = "\"<!doctype html><html><body bgcolor=\\\"white\\\"><center><h1>502 ArvanCloud</h1></center>       </body></html>\",         \"header\": {             \"Transfer-Encoding\": \"chunked\",             \"Keep-Alive\": \"timeout=65\",             \"AR-PoweredBy\": \"Arvan Cloud (arvancloud.com)\",             \"AR-ATIME\": \"0.002\",             \"AR-Request-ID\": \"1f337631978873b15a3e4263431cf173\",             \"Server\": \"ArvanCloud\",             \"AR-SID\": \"2080\",             \"Connection\": \"keep-alive\",             \"Date\": \"Wed, 09 Feb 2022 05:41:55 GMT\",             \"Content-Type\": \"text/html;\"         },         \"statusCode\": 502"
                }
            };
        }
    }
}

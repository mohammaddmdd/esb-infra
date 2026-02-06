using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Mediator.Dgt.Pod.Podium.SetOrder.Models;
using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.SetOrder.Shared;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> InavlidInnerResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInvalidNullResponseInnerResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInvalidEmptyResponseInnerResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInvalidResponseInnerResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInvalidTextResponseInnerResult().ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildInvalidNullResponseInnerResult()
        {
            ValidModel.Result.Result = null;

            return ValidModel;
        }

        private static Response BuildInvalidEmptyResponseInnerResult()
        {
            ValidModel.Result.Result = string.Empty;

            return ValidModel;
        }

        private static Response BuildInvalidResponseInnerResult()
        {
            ValidModel.Result.Result = " ";

            return ValidModel;
        }

        private static Response BuildInvalidTextResponseInnerResult()
        {
            ValidModel.Result.Result = "invalid text, To not able deserialize";

            return ValidModel;
        }

        public static TheoryData<InputTest> InvalidValueInnerResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.InvalidValue }, BuildInvalidErrorResponseInnerResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.InvalidValue }, BuildInvalidNotExistResponseInnerResultItems().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.InvalidValue }, BuildResponseInnerResultWithoutRequiredItem().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.InvalidValue }, BuildResponseInnerResultWithEmptyRequiredItem().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.InvalidValue }, BuildResponseInnerResultWithWhiteSpaceRequiredItem().ToJson()),
                };

                return theoryData;
            }
        }

        private static Response BuildInvalidErrorResponseInnerResult()
        {
            ValidModel.Result.Result = "{\"title\":\"NotFoundException\",\"description\":\"NotFoundException\"}";

            return ValidModel;
        }

        private static Response BuildInvalidNotExistResponseInnerResultItems()
        {
            ValidModel.Result.Result = new ResponseInnerResult { }.ToJson();

            return ValidModel;
        }

        private static Response BuildResponseInnerResultWithoutRequiredItem()
        {
            ValidModel.Result.Result = ValidModel.Result.Result = new ResponseInnerResult { OrderId = null }.ToJson();

            return ValidModel;
        }

        private static Response BuildResponseInnerResultWithEmptyRequiredItem()
        {
            ValidModel.Result.Result = ValidModel.Result.Result = new ResponseInnerResult { OrderId = string.Empty }.ToJson();

            return ValidModel;
        }

        private static Response BuildResponseInnerResultWithWhiteSpaceRequiredItem()
        {
            ValidModel.Result.Result = ValidModel.Result.Result = new ResponseInnerResult { OrderId = " " }.ToJson();

            return ValidModel;
        }

        public static Response BuildFailedModel()
        {
            return new Response
            {
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = true,
                Result = null,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }

        public static Response BuildServiceDownModel()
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

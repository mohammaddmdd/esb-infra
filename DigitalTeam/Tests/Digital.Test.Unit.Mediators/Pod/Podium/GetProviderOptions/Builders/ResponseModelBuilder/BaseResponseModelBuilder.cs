using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static ResponseInnerResult ValidInnerResultModel { get; }

        private static Response InvalidResponseInnerResult { get; set; }

        static BaseResponseModelBuilder()
        {
            ValidInnerResultModel = BuildInnerResult();
            ValidModel = BuildValidModel(ValidInnerResultModel);
            InvalidResponseInnerResult = BuildInvalidModel();
        }

        public static TheoryData<InputTest> NullResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, null, null).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, null, null).ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullResponseInnerResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, new ResponseResult(), null).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(), null).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, new ResponseResult(), string.Empty).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(), string.Empty).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, new ResponseResult(), " ").ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(), " ").ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidResponseInnerResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, new ResponseResult(), new ResponseInnerResult { }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(), new ResponseInnerResult { }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, new ResponseResult(), "invalid text, To not able deserialize").ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(), "invalid text, To not able deserialize").ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(true, new ResponseResult(), "{\"title\":\"NotFoundException\",\"description\":\"NotFoundException\"}").ToJson()),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(), "{\"title\":\"NotFoundException\",\"description\":\"NotFoundException\"}").ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidObjectResponseInnerResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = null, Options = new List<ResponseOption> { } }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = null, Options =  new List<ResponseOption> { new ResponseOption { } } }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = null, Options =  new List<ResponseOption> { new ResponseOption {To = null, From = null, OptionId = null, Title = null } } }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = new List<ResponseAvailableOption> { }, Options = null }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = new List<ResponseAvailableOption> { new ResponseAvailableOption { } }, Options = null }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = new List<ResponseAvailableOption> { new ResponseAvailableOption { Date = null, Deliveries = null, OptionIds = null } }, Options = null }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = new List<ResponseAvailableOption> { new ResponseAvailableOption { Deliveries = new List<ResponseDelivery> { } } }, Options = null }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = new List<ResponseAvailableOption> { new ResponseAvailableOption { Deliveries = new List<ResponseDelivery> { new ResponseDelivery { } } } }, Options = null }.ToJson()).ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , BuildInvalidResponseInnerResultModel(false, new ResponseResult(),
                    new ResponseInnerResult {AvailableOptions = new List<ResponseAvailableOption> { new ResponseAvailableOption { Deliveries = new List<ResponseDelivery> { new ResponseDelivery { Date = null, From = null, OptionId = null, To = null } } } }, Options = null }.ToJson()).ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildValidModel(ResponseInnerResult responseInnerResult)
        {
            return new Response()
            {
                ErrorCode = "0",
                HasError = false,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Result = new ResponseResult()
                {
                    Result = responseInnerResult?.ToJson()
                }
            };
        }

        private static Response BuildInvalidModel()
        {
            return new Response()
            {
                ErrorCode = "0",
                HasError = false,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Result = new ResponseResult()
                {
                    Result = null
                }
            };
        }

        private static ResponseInnerResult BuildInnerResult()
        {
            return new ResponseInnerResult
            {
                AvailableOptions = BuildResponseAvailableOptions(),
                Options = BuildResponseOptions()
            };
        }

        private static List<ResponseOption> BuildResponseOptions()
        {
            return new List<ResponseOption>
            {
                new ResponseOption()
                {
                    From = RandomGenerator.LongMaker.Get(),
                    To = RandomGenerator.LongMaker.Get(),
                    OptionId = RandomGenerator.LongMaker.Get(),
                    Title = RandomGenerator.StringMaker.Get()
                }
            };
        }

        private static List<ResponseAvailableOption> BuildResponseAvailableOptions()
        {
            return new List<ResponseAvailableOption>
            {
                new ResponseAvailableOption()
                {
                    Date = RandomGenerator.StringMaker.Get(10),
                    OptionIds = RandomGenerator.ListMaker.GetNullableLong(1),
                    Deliveries = BuildResponseDeliveries()
                }
            };
        }

        private static List<ResponseDelivery> BuildResponseDeliveries()
        {
            return new List<ResponseDelivery>
            {
                new ResponseDelivery()
                {
                    Date = RandomGenerator.StringMaker.Get(10),
                    From = RandomGenerator.LongMaker.Get(),
                    To = RandomGenerator.LongMaker.Get(),
                    OptionId = RandomGenerator.LongMaker.Get()
                }
            };
        }

        private static Response BuildInvalidResponseInnerResultModel(bool hasError, ResponseResult result, string resultInnerResult = null)
        {
            InvalidResponseInnerResult.HasError = hasError;
            InvalidResponseInnerResult.Result = result;

            if (result != null)
                InvalidResponseInnerResult.Result.Result = resultInnerResult;

            return InvalidResponseInnerResult;
        }
    }
}

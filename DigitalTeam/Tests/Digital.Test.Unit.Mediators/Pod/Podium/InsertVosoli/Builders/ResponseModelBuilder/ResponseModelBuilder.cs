using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models.ResponseModels;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        private static ResponseInnerResult EmptyInnerResponse => new ResponseInnerResult { };

        private static ResponseInnerResult EmptyEnvelope => new ResponseInnerResult { Envelope = new ResponseEnvelope() };

        private static ResponseInnerResult EmptyBody => new ResponseInnerResult { Envelope = new ResponseEnvelope() { Body = new ResponseBody() } };

        private static ResponseInnerResult EmptyInsertVirtualVosoliResponse => new ResponseInnerResult
        {
            Envelope = new ResponseEnvelope()
            { Body = new ResponseBody() { InsertVirtualVosoliResponse = new ResponseInsertVirtualVosoliResponse() } }
        };

        private static ResponseInnerResult EmptyInsertVirtualVosoliResult => new ResponseInnerResult
        {
            Envelope = new ResponseEnvelope()
            {
                Body = new ResponseBody()
                {
                    InsertVirtualVosoliResponse = new ResponseInsertVirtualVosoliResponse()
                    { InsertVirtualVosoliResult = new ResponseInsertVirtualVosoliResult() }
                }
            }
        };

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> InvalidInnerResult
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(null).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(string.Empty).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel("  ").ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel("{\"title\":\"NotFoundException\",\"description\":\"NotFoundException\"}").ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(EmptyInnerResponse.ToJson()).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(EmptyEnvelope.ToJson()).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(EmptyBody.ToJson()).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(EmptyInsertVirtualVosoliResponse.ToJson()).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel(EmptyInsertVirtualVosoliResult.ToJson()).ToJson()),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidInnerResultException
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerResultModel("invalid text, To not able deserialize").ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidInnerResultString
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerStringModel(null).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerStringModel(new List<string>()).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerStringModel(new List<string>() { null }).ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInnerStringModel(new List<string>() { "   " }).ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response
            {
                HasError = true,
                ErrorCode = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Count = 0,
                MessageId = 0,
                Ott = null,
                Result = null
            };
        }

        private static Response BuildInvalidInnerResultModel(string resultInnerResult)
        {
            var model = InvalidModelModel;
            model.Result = new ResponseData() { Result = resultInnerResult, StatusCode = (int)HttpStatusCode.InternalServerError };
            return model;
        }

        private static Response BuildInvalidInnerStringModel(List<string> list)
        {
            var model = InvalidModelModel;
            var responseInnerResult = ValidResponseInnerResult;
            responseInnerResult.Envelope.Body.InsertVirtualVosoliResponse.InsertVirtualVosoliResult.String = list;

            model.Result = new ResponseData() { Result = responseInnerResult.ToJson(), StatusCode = (int)HttpStatusCode.InternalServerError };
            return model;
        }
    }
}
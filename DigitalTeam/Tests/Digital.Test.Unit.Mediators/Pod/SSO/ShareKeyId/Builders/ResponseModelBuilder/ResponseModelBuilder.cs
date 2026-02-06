using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullListsModel().ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response
            {
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                Error = RandomGenerator.StringMaker.Get()
            };
        }

        public static TheoryData<InputTest> FailedStatusCode
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , ((int)HttpStatusCode.NotFound).ToSafeString()),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , ((int)HttpStatusCode.Unauthorized).ToSafeString())
                };

                return theoryData;
            }
        }

        private static Response BuildNullObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.User = null;
            model.ShareClients = null;
            model.DuplicateClientId = null;
            return model;
        }

        private static Response BuildNullListsModel()
        {
            var model = BuildBaseNullModel();
            model.ShareClients = new List<ResponseShareClient>();
            model.DuplicateClientId = new List<string>();
            return model;
        }
    }
}

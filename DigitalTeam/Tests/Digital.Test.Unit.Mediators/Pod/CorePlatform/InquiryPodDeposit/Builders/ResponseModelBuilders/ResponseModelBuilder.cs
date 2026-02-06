using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.InquiryPodDeposit.Builders.ResponseModelBuilders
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
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullListsModel().ToJson()),
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = "0",
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
            };
        }

        private static Response BuildNullObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Result.Owners = null;
            return model;
        }

        private static Response BuildNullListsModel()
        {
            var model = BuildBaseNullModel();
            model.Result.Owners = new List<ResponseOwners>();
            return model;
        }
    }
}

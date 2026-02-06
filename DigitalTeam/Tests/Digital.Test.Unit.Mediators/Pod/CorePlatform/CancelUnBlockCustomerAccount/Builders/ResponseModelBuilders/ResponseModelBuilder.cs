using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(6),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(10),
                Message = RandomGenerator.StringMaker.Get()
            };
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyListsModel().ToJson()),
                };

                return theoryData;
            }
        }

        private static Response BuildNullObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Result.BlockedUser = null;
            model.Result.Currency = null;
            model.Result.Wallet = null;
            model.Result.Issuer = null;
            model.Result.SrcGuild = null;
            model.Result.LetterInfo = null;
            model.Result.UnblockInfoSrvList = null;
            return model;
        }

        private static Response BuildEmptyListsModel()
        {
            var model = BuildBaseNullModel();
            model.Result.UnblockInfoSrvList = new List<ResponseUnblockInfoSrvList>();
            return model;
        }
    }
}

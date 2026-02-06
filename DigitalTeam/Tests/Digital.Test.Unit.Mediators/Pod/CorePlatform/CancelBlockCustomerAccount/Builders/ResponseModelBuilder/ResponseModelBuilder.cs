using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResponseModels;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelBlockCustomerAccount.Builders.ResponseModelBuilder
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
                ErrorCode = RandomGenerator.StringMaker.Get(),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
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
                };
                return theoryData;
            }
        }
        private static Response BuildNullObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Result.BlockedUser = null;
            model.Result.Currency = null;
            model.Result.LetterInfo = null;
            model.Result.Wallet = null;
            model.Result.Issuer = null;
            return model;
        }
    }
}

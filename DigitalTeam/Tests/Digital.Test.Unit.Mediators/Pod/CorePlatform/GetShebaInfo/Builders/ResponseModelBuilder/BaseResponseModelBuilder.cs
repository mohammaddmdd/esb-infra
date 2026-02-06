using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static Response ValidModelAccountActive { get; }
        public static Response ValidModelAccountBlocked { get; }
        public static Response ValidModelAccountWithDrawBlocked { get; }
        public static Response ValidModelOtherType { get; }


        public static Response ValidFakeModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModelAccountActive = BuildSuccessModel("ACCOUNT_ACTIVE");
            ValidModelAccountBlocked = BuildSuccessModel("ACCOUNT_BLOCKED");
            ValidModelAccountWithDrawBlocked = BuildSuccessModel("ACCOUNT_WITHDRAW_BLOCKED");
            ValidModelOtherType = BuildSuccessModel(RandomGenerator.StringMaker.Get());
            ValidFakeModel = BuildFakeSuccessModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModelAccountActive.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> FakeSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidFakeModel.ToJson())
                };

                return theoryData;
            }
        }
        private static Response BuildSuccessModel(string accountStatucCode)
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = "0",
                HasError = false,
                Message = string.Empty,
                MessageId = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = new Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels.ResponseShebaInfo()
                {
                    AccountComment = RandomGenerator.StringMaker.Get(),
                    AccountName = RandomGenerator.StringMaker.Get(),
                    AccountNumber = RandomGenerator.StringMaker.Get(),
                    AccountOwners = new List<Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels.ResponseAccountOwner>() { new Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels.ResponseAccountOwner() { FirstName = RandomGenerator.StringMaker.Get(), LastName = RandomGenerator.StringMaker.Get() } },
                    AccountStatus = RandomGenerator.StringMaker.Get(),
                    AccountStatusCode = accountStatucCode,
                    PaymentCode = RandomGenerator.StringMaker.Get(),
                    ReferenceNumber = RandomGenerator.StringMaker.Get(),
                    PaymentCodeValid = RandomGenerator.StringMaker.Get(),
                    RequestedIban = RandomGenerator.StringMaker.Get(),
                }


            };
        }
        private static Response BuildFakeSuccessModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = "0",
                HasError = false,
                Message = string.Empty,
                MessageId = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = new Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels.ResponseShebaInfo()
                {
                    AccountComment = RandomGenerator.StringMaker.Get(),
                    AccountName = RandomGenerator.StringMaker.Get(),
                    AccountNumber = RandomGenerator.StringMaker.Get(),
                    AccountOwners = new List<Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels.ResponseAccountOwner>() { new Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels.ResponseAccountOwner() { FirstName = RandomGenerator.StringMaker.Get(), LastName = RandomGenerator.StringMaker.Get() } },
                    AccountStatus = RandomGenerator.StringMaker.Get(),
                    AccountStatusCode = RandomGenerator.StringMaker.Get(),
                    PaymentCode = RandomGenerator.StringMaker.Get(),
                    ReferenceNumber = RandomGenerator.StringMaker.Get(),
                    PaymentCodeValid = RandomGenerator.StringMaker.Get(),
                    RequestedIban = RandomGenerator.StringMaker.Get(),
                }


            };
        }
    }
}
using Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models;
using Mediator.Ipg.CardAuthenticateFromSwitch;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Ipg.SSO.CardAuthenticateFromSwitchResult.Builders.RequestedModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static CardAuthenticateResponse ValidSuccessModel { get; }
        public static Result ValidFailedModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidSuccessModel = BuildValidSuccessModel();
            ValidFailedModel = BuildValidFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidSuccessModel.ToJson()),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.IncorrectCardNumber.ToSafeInt() },ValidFailedModel.ToJson()),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },string.Empty),
                };

                return theoryData;
            }
        }

        private static CardAuthenticateResponse BuildValidSuccessModel()
        {
            return new CardAuthenticateResponse()
            {
                IsSuccess = true,
                RsCode = 1,
                Message = "عمليات با موفقيت انجام شد",
                RefrenceNumber = "460806182637",
                SeqNumber = "5340",
                TransDate = "2021/10/28 13:13:20",
                AppliedPinValidationType = 1
            };
        }

        private static Result BuildValidFailedModel()
        {
            return new Result()
            {
                IsSuccess = false,
                RsCode = 30,
                Message = "اطلاعات كارت وارد شده نامعتبر است"
            };
        }
    }      
}

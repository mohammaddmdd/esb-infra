using Mediator.Ex.In.GetCardInformation.Result.Models;
using Mediator.Ipg.CardAuthenticateFromSwitch;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Internal.CMS.CardInformation.SSO.GetCardInformationResult.Builders.RequestedModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidCardAuthenticateSuccessModel().ToJson(), new object[]{ BuildValidCardInfoResponseSuccessModel().ToJson() }),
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
                    InputTest.Set(new [] { RsCodeResource.InvalidCardNumber.ToSafeInt() }, BuildValidCardAuthenticateSuccessModel().ToJson(), new object[]{ BuildValidCardInfoResponseFailedModel().ToJson() }),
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
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, string.Empty , new object[] { string.Empty }),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildValidCardAuthenticateSuccessModel().ToJson(), new object[]{ string.Empty }),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, string.Empty , new object[]{ BuildValidCardInfoResponseSuccessModel().ToJson() }),
                };

                return theoryData;
            }
        }

        private static CardAuthenticateResponse BuildValidCardAuthenticateSuccessModel()
        {
            return new CardAuthenticateResponse()
            {
                RefrenceNumber = "460806182637",
                SeqNumber = "5340",
                TransDate = "2021/10/28 13:13:20",
                AppliedPinValidationType = 1
            };
        }

        private static CardInfoResponse BuildValidCardInfoResponseSuccessModel()
        {
            return new CardInfoResponse()
            {
                IsSuccess = true,
                RsCode = 1,
                Message = "عمليات با موفقيت انجام شد",
                ResultData = new CardInfoResultData()
                {
                    CustomerFullName = "ناهيد هاحجيااد",
                    CardState = "3",
                    MainAccountNumber = "201.40.10018.1",
                    AccountType = "0",
                    NationalCode = "2146652584",
                    Mobile = "09125856545",
                    CardType = "1",
                    SubAccountNumbers = null,
                    CardOwnerCustomerNumber = "10018",
                    CardHolderCustomerNumber = "10018",
                }
            };
        }

        private static CardInfoResponse BuildValidCardInfoResponseFailedModel()
        {
            return new CardInfoResponse()
            {
                IsSuccess = false,
                RsCode = 1675,
                Message = "شماره کارت نامعتبر است"
            };
        }
    }
}

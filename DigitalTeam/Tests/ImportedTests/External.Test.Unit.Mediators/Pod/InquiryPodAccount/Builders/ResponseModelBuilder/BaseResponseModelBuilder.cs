using Mediator.Ex.Pod.InquiryPodAccount.Models.ResponseModels;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Pod.InquiryPodAccount.Models;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = 0,
                Message = "عملیات با موفقیت انجام شد",
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                Result = new ResponsePodAccount()
                {
                    CardNumber = RandomGenerator.StringMaker.Get(),
                    CellphoneNumber = RandomGenerator.StringMaker.Get(),
                    DepositNumber = RandomGenerator.StringMaker.Get(),
                    FirstName = RandomGenerator.StringMaker.Get(),
                    LastName = RandomGenerator.StringMaker.Get(),
                    NationalCode = RandomGenerator.StringMaker.Get(),
                    Sheba = RandomGenerator.StringMaker.Get(),
                    UserId = RandomGenerator.StringMaker.Get()
                }
            };
        }
    }
}

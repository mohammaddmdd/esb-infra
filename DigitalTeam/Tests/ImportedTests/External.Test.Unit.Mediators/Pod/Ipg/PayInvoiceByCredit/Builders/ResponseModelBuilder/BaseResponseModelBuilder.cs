using Xunit;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.PayInvoiceByCredit.Models;

namespace Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit.Builders.ResponseModelBuilder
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
                ErrorCode = 0,
                Message = "عملیات با موفقیت انجام شد",
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = "4687899b6ea369cb",
                Result = true
            };
        }
    }
}
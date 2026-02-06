using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.PayInvoiceByCredit.Models;

namespace Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.HasError)}", c => true),
                         DestructionSetting.Set($"{nameof(Response.Message)}", c => "اجازه پرداخت این فاکتور را ندارید"),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}", c => RandomGenerator.IntegerMaker.Get(0,20)),
                    }))
                };

                return theoryData;
            }
        }
    }
}
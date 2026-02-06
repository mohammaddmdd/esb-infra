using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models;
using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels;

namespace Test.Unit.Mediators.Pod.Ipg.IssueLoanPrimaryAmountInvoice.Builders.ResponseModelBuilder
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
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("hasError",c => true),
                         DestructionSetting.Set("message",c => "Invoice با شناسه 654564654 وجود ندارد"),
                         DestructionSetting.Set("errorCode",c => RandomGenerator.IntegerMaker.Get(0,10)),
                         DestructionSetting.Set("result"),
                    }))
                };

                return theoryData;
            }
        }
    }
}

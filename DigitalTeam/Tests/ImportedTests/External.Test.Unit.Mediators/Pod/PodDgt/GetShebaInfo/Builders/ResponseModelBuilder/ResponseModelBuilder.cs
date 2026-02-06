using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfo.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> SuccessModelNoSheba
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidFakeModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.HasError)}",c=>true),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}",c=>226),
                         DestructionSetting.Set($"{nameof(Response.Result)}",c=>null),
                         DestructionSetting.Set($"{nameof(Response.ReferenceNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(10)),
                         DestructionSetting.Set($"{nameof(Response.Message)}",c=>RandomGenerator.StringMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.Count)}",c=>RandomGenerator.StringMaker.GetNumeric(0)),
                         DestructionSetting.Set($"{nameof(Response.Ott)}",c=>RandomGenerator.StringMaker.Get()),
                    }))
                };

                return theoryData;
            }
        }
    }
}

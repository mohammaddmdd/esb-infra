using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.Ott.Models;

namespace Test.Unit.Mediators.Pod.Ipg.Ott.Builders.ResponseModelBuilders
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
                         DestructionSetting.Set($"{nameof(Response.HasError)}",c => true),
                         DestructionSetting.Set($"{nameof(Response.Message)}",c => RandomGenerator.StringMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}",c => RandomGenerator.IntegerMaker.Get(0,10)),
                         DestructionSetting.Set($"{nameof(Response.Ott)}",c=>null),
                    }))
                };

                return theoryData;
            }
        }
    }
}

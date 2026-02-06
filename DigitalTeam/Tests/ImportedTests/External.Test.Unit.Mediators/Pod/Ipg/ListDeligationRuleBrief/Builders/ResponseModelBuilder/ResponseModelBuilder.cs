using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models;

namespace Test.Unit.Mediators.Pod.Ipg.ListDeligationRuleBrief.Builders.ResponseModelBuilder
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
                         DestructionSetting.Set($"{nameof(Response.HasError)}", c => true),
                         DestructionSetting.Set($"{nameof(Response.Message)}", c => "ورودی عددی را صحیح وارد نمایید."),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}", c => RandomGenerator.IntegerMaker.Get(0,300)),
                         DestructionSetting.Set($"{nameof(Response.Result)}", c => null)
                    }))
                };

                return theoryData;
            }
        }
    }
}

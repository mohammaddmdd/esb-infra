using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models;

namespace Test.Unit.Mediators.Pod.Ipg.ListDeligationRuleBrief.Builders.RequestModelBuilder
{
    public class PeriodCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PeriodCode)}", c=> RandomGenerator.StringMaker.Get())
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PeriodCode)}", c=> "day_PERIOD")
                    })),
                };

                return theoryData;
            }
        }
    }
}

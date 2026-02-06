using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.SendOtp.Models;

namespace Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.RequestModelBuilders.Properties
{
    public class CodeLength : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.CodeLength)}",c => RandomGenerator.IntegerMaker.Get(1,3).ToString())
                    })),
                };

                return theoryData;
            }
        }
    }
}

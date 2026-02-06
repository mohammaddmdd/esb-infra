using Mediator.Ex.PodIpg.HandShake.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.RequestModelBuilder
{
    public class ClientId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidDgtPureModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestDgtPure.ClientId)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidDgtPureModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestDgtPure.ClientId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidDgtPureModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestDgtPure.ClientId)}", c => null)
                    })),
                };

                return theoryData;
            }
        }
    }
}

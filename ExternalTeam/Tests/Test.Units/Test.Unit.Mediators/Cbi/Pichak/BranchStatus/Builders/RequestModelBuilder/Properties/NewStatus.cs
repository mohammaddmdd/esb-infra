using Mediator.Pichak.BranchStatus;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder.Properties
{
    public class NewStatus : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.NewStatus)}",c=>string.Empty),
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() } ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.NewStatus)}"),
                    })),

                    InputTest.Set(new [] {RsCodeResource.WrongInputParameters.ToSafeInt()} ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.NewStatus)}",c=> null)
                    }))
                };
                return theoryData;
            }
        }
    }
}

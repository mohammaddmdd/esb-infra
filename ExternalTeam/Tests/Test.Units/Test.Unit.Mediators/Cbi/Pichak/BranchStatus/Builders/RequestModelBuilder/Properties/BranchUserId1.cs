using Mediator.Pichak.BranchStatus;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;


namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder.Properties
{
    public class BranchUserId1 : BaseRequestModelBuilder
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
                        DestructionSetting.Set($"{nameof(RequestModel.BranchUserId1)}",c=>string.Empty),
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() } ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.BranchUserId1)}"),
                    })),

                    InputTest.Set(new [] {RsCodeResource.WrongInputParameters.ToSafeInt()} ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.BranchUserId1)}",c=> null)
                    }))
                };
                return theoryData;
            }
        }
    }
}

using Mediator.Pichak.BranchStatus;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder.Properties
{
    public class BranchUserId2 : BaseRequestModelBuilder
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
                        DestructionSetting.Set($"{nameof(RequestModel.BranchUserId2)}",c=>string.Empty),
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() } ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.BranchUserId2)}"),
                    })),

                    InputTest.Set(new [] {RsCodeResource.WrongInputParameters.ToSafeInt()} ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.BranchUserId2)}",c=> null)
                    }))
                };
                return theoryData;
            }
        }
    }
}

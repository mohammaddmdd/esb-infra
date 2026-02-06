using Mediator.Pichak.BranchStatus;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder.Properties
{
    public class SayadId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.SayadId)}",c=> RandomGenerator.StringMaker.Get(18)),
                    })),

                    InputTest.Set(new []{ RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.SayadId)}",c=>string.Empty),
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() } ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.SayadId)}"),
                    })),

                    InputTest.Set(new [] {RsCodeResource.WrongInputParameters.ToSafeInt()} ,
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> ()
                    {
                        DestructionSetting.Set($"{nameof(RequestModel.SayadId)}",c=> null)
                    }))
                };
                return theoryData;
            }
        }
    }
}

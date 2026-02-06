using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Adonis.InsertUpdateTerminal.Models;

namespace Test.Unit.Mediators.Public.Adonis.Builders.RequestModelBuilder.Properties
{
    public class IsActive:BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(InputRequest.IsActive)}",c=>string.Empty)
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(InputRequest.IsActive)}",c=>null)
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{ nameof(InputRequest.IsActive)}")
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(InputRequest.IsActive)}",c=>1)
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(InputRequest.IsActive)}",c=>"true")
                    })),
                };

                return theoryData;
            }
        }
    }
}

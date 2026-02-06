using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.RequestModelBuilder.Properties
{
    public class NameInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>string.Empty)
                    }), new[] { nameof(InputRequestTest.Name) }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>null)
                    }), new[] { nameof(InputRequestTest.Name) }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}")
                    }), new[] { nameof(InputRequestTest.Name) })
                };

                return theoryData;
            }
        }
    }
}

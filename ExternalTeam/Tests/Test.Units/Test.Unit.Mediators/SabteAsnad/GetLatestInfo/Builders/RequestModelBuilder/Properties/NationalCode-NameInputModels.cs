using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.RequestModelBuilder.Properties
{
    public class NationalCodeNameInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {                    
                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}"),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}")
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>null),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}",c=>null)
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>string.Empty),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}",c=>string.Empty)
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}"),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}",c=>string.Empty)
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}"),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}",c=>null)
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>null),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}",c=>string.Empty)
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>string.Empty),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}")
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>string.Empty),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}",c=>null)
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new[]{ RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Name)}",c=>null),
                        DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}")
                    }), new[] { nameof(InputRequestTest.Name), nameof(InputRequestTest.NationalCode) })
                };

                return theoryData;
            }
        }
    }
}

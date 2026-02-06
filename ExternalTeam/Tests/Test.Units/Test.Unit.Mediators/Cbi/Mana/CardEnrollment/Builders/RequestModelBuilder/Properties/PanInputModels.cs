using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Builders.RequestModelBuilder.Properties
{
    internal class PanInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}",c=>string.Empty)
                    }), new[] { nameof(InputRequestTest.Pan) }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}",c=>null)
                    }), new[] { nameof(InputRequestTest.Pan) }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}")
                    }), new[] { nameof(InputRequestTest.Pan) }),
                    InputTest.Set(new[]{ RsCodeResource.InvalidCardLength.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}",c=>RandomGenerator.StringMaker.GetNumeric(15))
                    }), new[] { nameof(InputRequestTest.Pan) }),
                    InputTest.Set(new[]{ RsCodeResource.InvalidCardLength.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}",c=>RandomGenerator.StringMaker.GetNumeric(20))
                    }), new[] { nameof(InputRequestTest.Pan) }),
                     InputTest.Set(new[]{ RsCodeResource.InvalidCardLength.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}",c=>RandomGenerator.StringMaker.GetNumeric(17))
                    }), new[] { nameof(InputRequestTest.Pan) }),
                    
                    InputTest.Set(new[]{ RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Pan)}",c=>RandomGenerator.StringMaker.Get(16))
                    }), new[] { nameof(InputRequestTest.Pan) }),
                };

                return theoryData;
            }
        }
    }
}
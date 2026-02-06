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
    internal class MobileNumberInputModels : BaseRequestModelBuilder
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
                        DestructionSetting.Set($"{nameof(InputRequestTest.MobileNumber)}",c=>string.Empty)
                    }), new[] { nameof(InputRequestTest.MobileNumber) }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.MobileNumber)}",c=>null)
                    }), new[] { nameof(InputRequestTest.MobileNumber) }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.MobileNumber)}")
                    }), new[] { nameof(InputRequestTest.MobileNumber) }),
                    InputTest.Set(new[]{ RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.MobileNumber)}",c=>RandomGenerator.StringMaker.Get())
                    }), new[] { nameof(InputRequestTest.MobileNumber) })
                };

                return theoryData;
            }
        }
    }
}
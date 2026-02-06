using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Builders.RequestModelBuilder.Properties
{
    internal class CustomerNationalCodeInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var prop = nameof(InputRequestTest.CustomerNationalCode);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{prop}")
                    }), new[] { prop }),
                    InputTest.Set(new[]{ RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{prop}",c=>null )
                    }), new[] { prop }),
                    InputTest.Set(new[]{ RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{prop}",c=>string.Empty )
                    }), new[] { prop }),
                    InputTest.Set(new[]{ RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{prop}",c=>RandomGenerator.StringMaker.Get(10) )
                    }), new[] { prop }),
                };

                return theoryData;
            }
        }
    }
}


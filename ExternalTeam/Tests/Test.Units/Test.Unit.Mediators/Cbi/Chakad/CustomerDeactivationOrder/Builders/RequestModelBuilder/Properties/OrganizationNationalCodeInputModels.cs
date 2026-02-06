using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationOrder.Builders.RequestModelBuilder.Properties
{
    public class OrganizationNationalCodeInputModels:BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.OrganizationNationalCode)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.OrganizationNationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.OrganizationNationalCode)}")
                    }),new []{ nameof(InputRequestTest.OrganizationNationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.OrganizationNationalCode)}", c => null)
                    }),new []{ nameof(InputRequestTest.OrganizationNationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.OrganizationNationalCode)}", c => RandomGenerator.StringMaker.Get())
                    }),new []{ nameof(InputRequestTest.OrganizationNationalCode) }),
                };

                return theoryData;
            }
        }
    }
}

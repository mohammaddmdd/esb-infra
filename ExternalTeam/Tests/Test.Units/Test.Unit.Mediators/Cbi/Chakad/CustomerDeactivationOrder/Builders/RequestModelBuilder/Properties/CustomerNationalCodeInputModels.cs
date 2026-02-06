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
    public class CustomerNationalCodeInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {                
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomerNationalCode)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.CustomerNationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomerNationalCode)}")
                    }),new []{ nameof(InputRequestTest.CustomerNationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomerNationalCode)}", c => null)
                    }),new []{ nameof(InputRequestTest.CustomerNationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomerNationalCode)}", c => RandomGenerator.StringMaker.Get())
                    }),new []{ nameof(InputRequestTest.CustomerNationalCode) }),                    
                };

                return theoryData;
            }
        }
    }
}

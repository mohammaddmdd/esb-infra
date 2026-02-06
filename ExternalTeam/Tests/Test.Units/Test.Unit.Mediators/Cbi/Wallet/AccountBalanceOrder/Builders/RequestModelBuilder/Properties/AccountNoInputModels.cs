using Test.Unit.Mediators.Cbi.Wallet.AccountBalanceOrder.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalanceOrder.Builders.RequestModelBuilder.Properties
{
    internal class AccountNoInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var propertyName = nameof(InputRequestTest.AccountNo);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}")
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => null)
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => string.Empty)
                    }),new []{ propertyName}),
                    
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => RandomGenerator.StringMaker.GetNumeric(31))
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => RandomGenerator.StringMaker.Get(30))
                    }),new []{ propertyName}),
                };

                return theoryData;
            }
        }
    }
}
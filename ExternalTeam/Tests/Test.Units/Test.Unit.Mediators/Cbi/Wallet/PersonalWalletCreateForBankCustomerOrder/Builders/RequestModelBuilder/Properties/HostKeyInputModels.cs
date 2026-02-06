using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerOrder.Models;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerOrder.Builders.RequestModelBuilder.Properties
{
    public class HostKeyInputModels:BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.HostKey)}")
                    }),new []{ nameof(InputRequestTest.HostKey) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.HostKey)}", c => null)
                    }),new []{ nameof(InputRequestTest.HostKey) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.HostKey)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.HostKey) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.HostKey)}", c => RandomGenerator.StringMaker.GetNumeric(4))
                    }),new []{ nameof(InputRequestTest.HostKey) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.HostKey)}", c => RandomGenerator.StringMaker.Get())
                    }),new []{ nameof(InputRequestTest.HostKey) }),
                };

                return theoryData;
            }
        }
    }
}

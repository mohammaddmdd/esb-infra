using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Models;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Builders.RequestModelBuilder.Properties
{
    public class PersonalWalletAccountNoInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.PersonalWalletAccountNo)}")
                    }),new []{ nameof(InputRequestTest.PersonalWalletAccountNo) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PersonalWalletAccountNo)}", c => null)
                    }),new []{ nameof(InputRequestTest.PersonalWalletAccountNo) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PersonalWalletAccountNo)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.PersonalWalletAccountNo) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PersonalWalletAccountNo)}", c => RandomGenerator.StringMaker.GetNumeric(31))
                    }),new []{ nameof(InputRequestTest.PersonalWalletAccountNo) }),

                };

                return theoryData;
            }
        }
    }
}

using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepareOrder.Models;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepareOrder.Builders.RequestModelBuilder.Properties
{
    public class NationalCodeInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}")
                    }),new []{ nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}", c => null)
                    }),new []{ nameof(InputRequestTest.NationalCode) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.NationalCode)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.NationalCode) })                    
                };

                return theoryData;
            }
        }
    }
}

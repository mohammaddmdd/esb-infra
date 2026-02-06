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
    public class ProductIDInputModels:BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProductID)}")
                    }),new []{ nameof(InputRequestTest.ProductID) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProductID)}", c => null)
                    }),new []{ nameof(InputRequestTest.ProductID) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProductID)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.ProductID) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProductID)}", c => RandomGenerator.StringMaker.GetNumeric(5))
                    }),new []{ nameof(InputRequestTest.ProductID) }),
                };

                return theoryData;
            }
        }
    }
}

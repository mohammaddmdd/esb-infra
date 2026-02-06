using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Builders.RequestModelBuilder.Properties
{
    internal class ShaparakTIDInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.ShaparakTID)}")
                    }),new []{ nameof(InputRequestTest.ShaparakTID) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ShaparakTID)}", c => null)
                    }),new []{ nameof(InputRequestTest.ShaparakTID) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ShaparakTID)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.ShaparakTID) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ShaparakTID)}", c => RandomGenerator.StringMaker.Get(7))
                    }),new []{ nameof(InputRequestTest.ShaparakTID) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ShaparakTID)}", c => RandomGenerator.StringMaker.Get(65))
                    }),new []{ nameof(InputRequestTest.ShaparakTID) }),
                };

                return theoryData;
            }
        }
    }
}
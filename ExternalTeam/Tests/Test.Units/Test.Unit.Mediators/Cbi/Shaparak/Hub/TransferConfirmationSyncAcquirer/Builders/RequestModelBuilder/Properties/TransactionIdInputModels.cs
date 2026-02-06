using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Builders.RequestModelBuilder.Properties
{
    internal class TransactionIdInputModels : BaseRequestModelBuilder
    {

        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {                   
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TransactionId)}", c => RandomGenerator.StringMaker.Get(7))
                    }),new []{ nameof(InputRequestTest.TransactionId) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TransactionId)}", c => RandomGenerator.StringMaker.Get(66))
                    }),new []{ nameof(InputRequestTest.TransactionId) }),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TransactionId)}")
                    }),new []{ nameof(InputRequestTest.TransactionId) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TransactionId)}", c => null)
                    }),new []{ nameof(InputRequestTest.TransactionId) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TransactionId)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.TransactionId) }),
                };

                return theoryData;
            }
        }
    }
}
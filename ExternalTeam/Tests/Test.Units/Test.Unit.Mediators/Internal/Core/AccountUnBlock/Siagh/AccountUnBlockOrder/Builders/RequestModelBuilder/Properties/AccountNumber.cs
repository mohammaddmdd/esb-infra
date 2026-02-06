using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class AccountNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.Theshebanumberisinvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.Theshebanumberisinvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}" , c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.Theshebanumberisinvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.Theshebanumberisinvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}", c => RandomGenerator.StringMaker.Get())
                    })),

                    InputTest.Set(new [] { RsCodeResource.Theshebanumberisinvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}", c => RandomGenerator.StringMaker.Get(24))
                    })),
                };
                return theoryData;
            }
        }
    }
}
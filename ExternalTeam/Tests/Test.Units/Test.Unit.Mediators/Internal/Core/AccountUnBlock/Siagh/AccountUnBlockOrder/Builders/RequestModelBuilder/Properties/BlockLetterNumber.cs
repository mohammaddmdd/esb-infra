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
    internal class BlockLetterNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidLetterNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidLetterNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}" , c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidLetterNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}" , c => 0)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidLetterNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidLetterNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}", c => RandomGenerator.StringMaker.Get())
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidLetterNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}", c => RandomGenerator.StringMaker.Get(17))
                    })),
                };
                return theoryData;
            }
        }
    }
}
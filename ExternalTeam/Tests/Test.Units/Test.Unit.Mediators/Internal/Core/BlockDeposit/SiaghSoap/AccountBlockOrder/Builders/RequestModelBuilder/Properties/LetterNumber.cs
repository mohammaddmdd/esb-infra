using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using Xunit;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class LetterNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(17))
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}",c=>RandomGenerator.StringMaker.Get())
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}",c=>string.Empty)
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterNumber)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

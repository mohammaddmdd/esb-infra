using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Shared;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Builders.RequestModelBuilder.Properties
{
    internal class LetterNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.LetterNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(17))
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.LetterNumber)}",c=>RandomGenerator.StringMaker.Get())
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.LetterNumber)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.LetterNumber)}",c=>string.Empty)
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidLetterNumber },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.LetterNumber)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

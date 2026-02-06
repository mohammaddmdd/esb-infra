using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Shared;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Builders.RequestModelBuilder.Properties
{
    internal class AccountNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRscodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.AccountNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(17))
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.AccountNumber)}",c=>RandomGenerator.StringMaker.Get())
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.AccountNumber)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.AccountNumber)}",c=>string.Empty)
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.AccountNumber)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

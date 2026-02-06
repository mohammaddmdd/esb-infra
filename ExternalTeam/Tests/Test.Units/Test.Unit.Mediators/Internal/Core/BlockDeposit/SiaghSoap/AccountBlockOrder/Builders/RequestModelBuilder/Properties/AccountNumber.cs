using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class AccountNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRsCodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(17))
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}",c=>RandomGenerator.StringMaker.Get())
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}",c=>string.Empty)
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.TheShebaNumberIsInvalid },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AccountNumber)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

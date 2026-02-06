using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Models;

namespace Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder.Properties
{
    class TerminalTypeCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.TerminalTypeCode)}")
                    })),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.TerminalTypeCode)}",c=>RandomGenerator.StringMaker.Get())
                    }))
                };
                return theoryData;
            }
        }
    }
}

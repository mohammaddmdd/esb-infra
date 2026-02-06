using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Models;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Shared;

namespace Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder.Properties
{
    public class OtpRequesterId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.OtpRequesterId)}",c=>RandomGenerator.StringMaker.GetNumeric(10))
                    }))
                };
                return theoryData;
            }
        }
    }
}

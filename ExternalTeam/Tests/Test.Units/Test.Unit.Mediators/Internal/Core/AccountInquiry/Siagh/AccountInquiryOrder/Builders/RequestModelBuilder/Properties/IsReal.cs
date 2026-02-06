using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Shared;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Builders.RequestModelBuilder.Properties
{
    internal class IsReal : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRscodeType.UnknownError },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.IsReal)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.UnknownError },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.IsReal)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

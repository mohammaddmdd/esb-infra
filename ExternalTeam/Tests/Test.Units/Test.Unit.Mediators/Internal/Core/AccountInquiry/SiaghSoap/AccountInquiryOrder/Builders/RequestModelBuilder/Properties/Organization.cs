using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Ahkam.AccountInquiry.Order.Shared;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Builders.RequestModelBuilder.Properties
{
    internal class Organization : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidOrganization },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.Organization)}",c=>RandomGenerator.IntegerMaker.Get(4,9).ToString())
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidOrganization },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.Organization)}",c=>RandomGenerator.StringMaker.Get())
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidOrganization },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.Organization)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRscodeType.InvalidOrganization },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InternalInputRequest.Organization)}",c=>string.Empty)
                    })),
                };
                return theoryData;
            }
        }
    }
}

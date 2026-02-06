using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Order.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Ipg.SSO.CardAuthenticateFromSwitchOrder.Builders.RequestedModelBuilder
{
    public class ExpireMonth : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.ExpireMonth)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.ExpMonthIsInvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.ExpireMonth)}",c => RandomGenerator.IntegerMaker.Get(13,100))
                    })),

                    InputTest.Set(new [] { RsCodeResource.ExpMonthIsInvalid.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.ExpireMonth)}",c => RandomGenerator.IntegerMaker.Get(-100,0))
                    })),
                };

                return theoryData;
            }
        }
    }
}

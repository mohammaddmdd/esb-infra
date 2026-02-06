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
    public class Pin2 : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Pin2)}",c=>string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Pin2)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Pin2)}",c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.PasswordLengthIsIncorrect.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Pin2)}",c => RandomGenerator.StringMaker.GetNumeric(4))
                    })),

                    InputTest.Set(new [] { RsCodeResource.PasswordLengthIsIncorrect.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Pin2)}",c => RandomGenerator.StringMaker.GetNumeric(13))
                    })),
                };

                return theoryData;
            }
        }
    }
}

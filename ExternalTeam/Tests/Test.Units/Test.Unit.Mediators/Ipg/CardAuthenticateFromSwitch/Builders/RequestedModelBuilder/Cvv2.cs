using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ipg.CardAuthenticateFromSwitch;
using Mediator.Ipg.CardAuthenticateFromSwitch.Models;


namespace Test.Unit.Mediators.Ipg.CardAuthenticateFromSwitch.Builders.RequestedModelBuilder
{
    public class Cvv2 : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.Cvv2)}")
                    })),                  

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Cvv2)}", c => null)
                    })),
                };

                return theoryData;
            }
        }
    }
}

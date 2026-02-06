using Xunit;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Digital.Test.Unit.Shared.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetUserProfile.Builders.RequestModelBuilder
{
    public class Token : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.Token)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Token)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Token)}", c => null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

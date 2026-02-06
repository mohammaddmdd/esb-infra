using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Builders.RequestModelBuilder.ExceptionProperties
{
    public class EventId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.EventId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.EventId)}", c => null)
                    }))
                };

                return theoryData;
            }
        }
    }
}
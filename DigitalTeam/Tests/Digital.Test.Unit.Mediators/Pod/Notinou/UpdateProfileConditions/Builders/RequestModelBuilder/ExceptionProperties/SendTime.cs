using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Builders.RequestModelBuilder.ExceptionProperties
{
    public class SendTime : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateOrTime.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"Conditions[0].TimeRestriction.SendTime", c => "15:10")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidDateOrTime.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"Conditions[0].TimeRestriction.SendTime", c => "15:61")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidDateOrTime.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"Conditions[0].TimeRestriction.SendTime", c => "15:1005")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidDateOrTime.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"Conditions[0].TimeRestriction.SendTime", c => "15:10:1")
                    }))
                };

                return theoryData;
            }
        }
    }
}
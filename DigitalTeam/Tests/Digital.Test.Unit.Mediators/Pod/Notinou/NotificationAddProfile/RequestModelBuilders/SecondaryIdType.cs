using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using System.Collections.Generic;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile.RequestModelBuilders
{
    public class SecondaryIdType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"InputRequest.ExtraInfo[0].SecondaryIdType",c=>null)
                    })),
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"InputRequest.ExtraInfo[0].SecondaryIdType"),
                    })),
                };

                return theoryData;
            }
        }
    }
}

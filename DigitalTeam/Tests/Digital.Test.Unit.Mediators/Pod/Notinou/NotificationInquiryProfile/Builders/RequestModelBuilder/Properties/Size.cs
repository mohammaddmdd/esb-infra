using System.Collections.Generic;
using System.Text;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.RequestModelBuilder.Properties
{
    public class Size : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModelSizeExceed
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Size)}",c=>100)
                    })),
                };

                return theoryData;
            }
        }
    }
}

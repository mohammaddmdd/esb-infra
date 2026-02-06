using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;

namespace Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.RequestModelBuilder.Properties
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

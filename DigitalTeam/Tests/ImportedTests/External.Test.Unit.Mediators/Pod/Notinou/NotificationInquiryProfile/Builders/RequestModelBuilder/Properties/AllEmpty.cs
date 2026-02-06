using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.RequestModelBuilder.Properties
{
    public class AllEmptySize : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModelSizeExceed
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.OnePrarameterIsMandatory.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Size)}",c=>c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.Offset)}",c=>c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.Owner)}",c=>c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryId)}",c=>c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryIdType)}",c=>c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryId)}",c=>c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryIdType)}",c=>c=null)
                    })),
                };

                return theoryData;
            }
        }
    }
}



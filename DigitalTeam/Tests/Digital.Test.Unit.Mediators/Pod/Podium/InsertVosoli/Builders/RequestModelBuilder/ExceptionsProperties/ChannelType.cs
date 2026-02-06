using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.RequestModelBuilder.ExceptionsProperties
{
    public class ChannelType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidPaymentMethodCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_channel_type",c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPaymentMethodCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_channel_type")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPaymentMethodCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_channel_type",c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPaymentMethodCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_channel_type",c => "1")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPaymentMethodCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_channel_type",c => "123")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPaymentMethodCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_channel_type",c => "1a2")
                    }))
                };

                return theoryData;
            }
        }
    }
}
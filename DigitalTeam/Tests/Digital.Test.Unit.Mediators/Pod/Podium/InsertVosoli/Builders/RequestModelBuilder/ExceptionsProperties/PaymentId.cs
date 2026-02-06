using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.RequestModelBuilder.ExceptionsProperties
{
    public class PaymentId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SystemError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_payment_id",c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.SystemError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_payment_id",c => "12345678911111")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SystemError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_payment_id",c => "12345a6789111")
                    }))
                };

                return theoryData;
            }
        }
    }
}
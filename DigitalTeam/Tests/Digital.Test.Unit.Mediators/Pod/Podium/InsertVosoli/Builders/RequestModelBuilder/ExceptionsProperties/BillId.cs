using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.RequestModelBuilder.ExceptionsProperties
{
    public class BillId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id",c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id",c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id",c => "123456789111")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id",c => "12345678911111")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id",c => "12345a6789111")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBillIdentification.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("p_bill_id",c => "0123456789111")
                    }))
                };

                return theoryData;
            }
        }
    }
}
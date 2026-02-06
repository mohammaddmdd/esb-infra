using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models;
using System.Collections.Generic;
using Xunit;
namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelBlockCustomerAccount.Builders.RequestModelBuilder
{
    public class Iban :BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c => "IR1")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c => "ir1")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c => "Ir1")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c => "iR1")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c => "i1")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c => "i4554r515IR4562I")
                    }))
                };

                return theoryData;
            }
        }
    }
}

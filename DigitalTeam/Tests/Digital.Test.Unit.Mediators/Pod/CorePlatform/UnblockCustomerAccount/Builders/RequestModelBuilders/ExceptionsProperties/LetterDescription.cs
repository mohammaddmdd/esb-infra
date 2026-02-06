using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Builders.RequestModelBuilders.ExceptionsProperties
{
    public class LetterDescription : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterDescription)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterDescription)}",c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.LetterDescription)}",c => " ")
                    }))
                };

                return theoryData;
            }
        }
    }
}

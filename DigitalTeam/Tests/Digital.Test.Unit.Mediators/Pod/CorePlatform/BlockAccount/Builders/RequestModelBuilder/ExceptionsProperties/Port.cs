using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Builders.RequestModelBuilder.ExceptionsProperties
{
    public class Port : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Port)}",c => "pod")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Port)}",c => "p")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Port)}",c => "Pod ")
                    })),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessPortModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.Port)}", c => string.Empty)
                    })),
                };
                return theoryData;
            }
        }
    }
}
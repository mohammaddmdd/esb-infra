using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Builders.RequestModelBuilder.ExceptionProperties
{
    public class PrimaryId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryId)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryId)}", c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryId)}", c => " ")
                    }))
                };

                return theoryData;
            }
        }
    }
}
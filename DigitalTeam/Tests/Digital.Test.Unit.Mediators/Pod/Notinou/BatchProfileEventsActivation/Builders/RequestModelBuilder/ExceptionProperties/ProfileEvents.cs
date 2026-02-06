using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.InputRequestModels;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Builders.RequestModelBuilder.ExceptionProperties
{
    public class ProfileEvents : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProfileEvents)}", c => new List<InputProfileEventTest>())
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProfileEvents)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProfileEvents)}", c => null)
                    }))
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> MaxSizeModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ProfileEvents)}", c => new List<InputProfileEventTest> { new InputProfileEventTest(), new InputProfileEventTest(), new InputProfileEventTest() })
                    }))
                };

                return theoryData;
            }
        }
    }
}
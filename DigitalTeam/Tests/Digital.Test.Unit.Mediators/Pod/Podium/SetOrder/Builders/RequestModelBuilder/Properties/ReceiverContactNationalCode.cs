using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.SetOrder.Models;
using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.RequestModelBuilder.Properties
{
    public class ReceiverContactNationalCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Receiver)}.{nameof(InputReceiver.Contact)}.{nameof(InputReceiverContact.NationalCode)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Receiver)}.{nameof(InputReceiver.Contact)}.{nameof(InputReceiverContact.NationalCode)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Receiver)}.{nameof(InputReceiver.Contact)}.{nameof(InputReceiverContact.NationalCode)}", c => null)
                    })),
                };

                return theoryData;
            }
        }
    }
}

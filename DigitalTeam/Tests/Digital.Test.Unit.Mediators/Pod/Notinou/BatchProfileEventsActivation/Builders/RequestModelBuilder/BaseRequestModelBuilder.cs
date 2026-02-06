using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.InputRequestModels;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest SuccessRequestModel { get; }

        public static InputRequestTest InputRequestWithFullNullInputProfileEventModel { get; }

        static BaseRequestModelBuilder()
        {
            SuccessRequestModel = BuildValidModel();
            InputRequestWithFullNullInputProfileEventModel = BuildInputRequestWithFullNullInputProfileEvent();
        }

        private static InputRequestTest BuildValidModel()
        {
            return BuildSuccessInputRequest();
        }

        private static InputRequestTest BuildInputRequestWithFullNullInputProfileEvent()
        {
            return new InputRequestTest()
            {
                ProfileEvents = new List<InputProfileEventTest>
                {
                    BaseModelGenerator<InputProfileEventTest>.BuildCustomizeObject(null, true)
                }
            };
        }
    }
}
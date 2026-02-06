using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Models;
using Digital.Test.Unit.Shared.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest SuccessRequestModel { get; }

        static BaseRequestModelBuilder()
        {
            SuccessRequestModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return BuildSuccessInputRequest();
        }
    }
}

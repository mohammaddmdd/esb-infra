using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models;
using Digital.Test.Unit.Shared.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Builders.RequestModelBuilders
{
    public class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest SuccessRequestModel { get; set; }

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

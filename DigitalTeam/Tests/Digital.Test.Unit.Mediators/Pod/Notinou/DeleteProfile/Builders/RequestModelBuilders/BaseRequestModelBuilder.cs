using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile.Builders.RequestModelBuilders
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

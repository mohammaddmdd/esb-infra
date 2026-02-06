using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models;
using Test.Unit.Shared.Models;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.RequestModelBuilders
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
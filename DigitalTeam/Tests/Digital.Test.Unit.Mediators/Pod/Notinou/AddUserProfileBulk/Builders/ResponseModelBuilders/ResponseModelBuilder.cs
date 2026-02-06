using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Builders.ResponseModelBuilders
{
    internal class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public ResponseTest FailedModel { get; }

        public ResponseTest DuplicatedModel { get; set; }

        public ResponseTest FullNullModel { get; set; }

        public ResponseModelBuilder()
        {
            FailedModel = BuildFailedModel();
            DuplicatedModel = BuildDuplicateModel();
            FullNullModel = BuildFullnullModel();
        }

        private static ResponseTest BuildFailedModel()
        {
            var model = BuildValidModel();
            model.HasError = true;
            model.ErrorCode = "-4000";
            return model;

        }
        private static ResponseTest BuildFullnullModel()
        {
            var model = BuildBaseNullModel();
            model.ErrorCode = null;
            return model;
        }
        private static ResponseTest BuildDuplicateModel()
        {
            var model = BuildValidModel();
            model.HasError = true;
            model.ErrorCode = "102";
            return model;
        }
    }
}

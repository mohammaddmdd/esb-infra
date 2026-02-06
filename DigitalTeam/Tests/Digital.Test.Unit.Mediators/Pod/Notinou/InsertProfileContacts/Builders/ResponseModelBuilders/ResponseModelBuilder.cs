using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public ResponseTest FailedModel { get; }

        public ResponseTest DuplicatedModel { get; set; }

        public ResponseModelBuilder()
        {
            FailedModel = BuildFailedModel();
            DuplicatedModel = BuildDuplicateModel();
        }

        private static ResponseTest BuildFailedModel()
        {
            var model = BuildValidModel();
            model.HasError = true;
            model.ErrorCode = "-4000";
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
